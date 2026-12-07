-- 玩家全局状态：由 InitializePlayer 初始化，并供行为函数共享。
local Player = {
    GameObject = nil,
    Input = nil,
    Transform = nil,
    InputActions = nil,
    Controller = nil,
    MoveAction = nil,
    MaxMoveSpeed = 5,
    MinMoveSpeed = 2,
    CurrentMoveSpeed = 0,
    TargetSpeed = 0,
    DeltaSpeed = 0.9
}

function Player.InitializePlayer()
    Player.GameObject = CS.UnityEngine.GameObject.FindWithTag("Player")
    if Player.GameObject == nil then
        error("Player Error: 无法找到 Player 标签的游戏对象")
    end

    Player.Input = Player.GameObject:GetComponent(typeof(CS.GameFramework.Character.Player.PlayerInput))
    if Player.Input == nil then
        error("Player Error: 无法获取到 PlayerInput 脚本组件")
    end

    Player.Transform = Player.GameObject:GetComponent(typeof(CS.UnityEngine.Transform))
    if Player.Transform == nil then
        error("Player Error: 无法获取玩家对象 Transform 组件")
    end

    Player.InputActions = Player.Input.playerInputActions
    if Player.InputActions == nil then
        error("Player Error: 无法获取到 PlayerInput.playerInputActions")
    end

    Player.Controller = Player.GameObject:GetComponent(typeof(CS.UnityEngine.CharacterController))
    if Player. Controller == nil then
        error("Player Error: 无法获取到 CharacterController 组件")
    end

    Player.MoveAction = Player.Input:GetAction("Player", "PlayerMove")
    if Player.MoveAction == nil then
        error("Player Error: 无法获取到 Player/PlayerMove InputAction")
    end

    Player.TargetSpeed = Player.MinMoveSpeed

    CS.UnityEngine.Debug.Log("MaxSpeed:"..Player.MaxMoveSpeed.."\nMinSpeed:"..Player.MinMoveSpeed)
end

function Player.BindActions()
    if Player.Input == nil then
        error("Player Error: 请先调用 InitializePlayer 初始化玩家")
    end

    local SprintAction = Player.Input:GetAction("Player", "PlayerSprint")
    if SprintAction == nil then
        error("Player Error: 无法获取到 Player/PlayerSprint InputAction")
    end

    Player.Input:RegisterStarted(SprintAction, function()
        Player.Sprint(Player.MaxMoveSpeed)
    end)
    Player.Input:RegisterCanceled(SprintAction, function()
        Player.EndSprint(Player.MinMoveSpeed)
    end)
end

-- 玩家移动行为
function Player.Move(value, currentSpeed)
    local moveDirection = CS.UnityEngine.Vector3(value.x, 0, value.y)
    Player.Transform.position =
    Player.Transform.position + CS.UnityEngine.Time.deltaTime * currentSpeed * moveDirection
end

function Player.Sprint(targetSpeed)
    Player.TargetSpeed = targetSpeed
end

function Player.EndSprint(targetSpeed)
    Player.TargetSpeed = targetSpeed
end

function Player.Jump()
end

function Player.Crouch(targetSpeed)
    Player.TargetSpeed = targetSpeed
end

function Player.Attack()
end

function Player.Aim(targetSpeed)
    Player.TargetSpeed = targetSpeed
end

function Player.Interact()
end

return Player
