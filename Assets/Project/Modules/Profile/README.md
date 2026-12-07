# Profile 存档工作流

Profile 模块负责管理存档映射，并支持将完整存档写入或从 JSON、XML、二进制文件读取。外层文件格式由 `ProfileFileType` 选择；字段值的表示和校验由 `ProfileDataType` 决定。

## 数据结构

- `GameProfileMap` 表示一份存档，包含存档类别、名称、文件格式、文件路径和字段列表。
- `profileDatasList` 中每个条目由字段键和 `ProfileData` 组成。
- `ProfileData` 包含字段名称、数据类型和 `ProfileDataValue`。`ProfileDataValue` 始终以字符串保存。

## 字段值与类型校验

保存前，`CheckBeforeSaving()` 会检查字段键、字段内容和数据类型。当前校验规则如下：

| `DataType` | `ProfileDataValue` 格式 / 校验方式 |
| --- | --- |
| `Int` | 逐字符使用 `char.IsDigit` 校验；当前不接受负号 |
| `Float` | 使用 `float.TryParse` 校验 |
| `Boolean` | 使用 `bool.TryParse` 校验 |
| `String` | 不做额外格式校验，按原字符串保存 |
| `Dictionary` | 必须是 JSON 对象，能反序列化为 `Dictionary<string, object>` |
| `List` | 必须是 JSON 数组，能反序列化为 `List<object>` |

List 和 Dictionary 的 JSON 格式是字段值的约定，与外层存档文件格式无关。例如：

```json
{"volume":0.8,"muted":false}
```

```json
["item_a","item_b"]
```

以上 JSON 文本放在 `ProfileDataValue` 字符串中。存为 XML 或二进制时，外层仍分别由 XML 序列化器或二进制写入器处理，字段值字符串中的 JSON 内容保持不变。

当前校验只确认 List/Dictionary 字段值是有效 JSON，且顶层结构分别是数组或对象；它不会根据之后读取时指定的 `T`、`TKey` 或 `TValue` 校验每个元素的具体类型。调用具体类型的反序列化 API 时，内容仍需与所选泛型类型兼容。

## 写入与读取流程

### 写入

`ProfileManager.WriteProfileToFile()` 先检查路径，再统一调用 `CheckBeforeSaving()`。校验通过后，根据 `profileFileType` 选择对应写入方式：

- `Json`：使用 Newtonsoft.Json 序列化完整的 `GameProfileMap`。
- `Xml`：使用 XML 序列化器写入映射数据。
- `Binary`：使用 `BinaryWriter` 按字段顺序写入映射数据。

因此，无论外层选择哪种格式，List/Dictionary 字段值都必须符合 JSON 数组/对象格式。

### 读取

`ProfileManager.LoadGameProfiles()` 根据 `profileFileType` 读取完整存档映射：

- `Json`：使用 Newtonsoft.Json 填充 `GameProfileMap`。
- `Xml`：使用 XML 反序列化器还原映射。
- `Binary`：使用 `BinaryReader` 按对应顺序还原映射。

当前 `GameProfileMap` 提供的 `GetListFromJsonFile<T>()` 和 `GetDictionaryFromJsonFile<TKey, TValue>()` 会先要求外层格式为 `Json`，再检查字段 `DataType` 并反序列化 `ProfileDataValue`。因此，这两个辅助方法目前不能用于 XML 或二进制存档。

## XML / Binary 类型化读取状态

XML 和 Binary 的完整存档映射读写方法已实现；但从这两种格式读取后，按字段类型将 List/Dictionary 的 JSON 字符串还原为具体 C# 集合的辅助方法尚未实现。

后续添加这类读取方法时，应先由对应格式的解析器还原 `GameProfileMap`，再使用 Newtonsoft.Json 按请求的泛型类型解析字段 `ProfileDataValue`。外层解析继续遵循 XML 或二进制格式，字段集合的内容继续遵循 JSON 格式。
