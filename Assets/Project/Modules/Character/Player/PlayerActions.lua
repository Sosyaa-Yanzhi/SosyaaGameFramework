-- PlayerActions.lua
local playerObejct = CS.UnityEngine.GameObject.FindWithTag("Player")
local playerInputComp = playerObejct:GetComponent(typeof(CS.GameFramework.Character.Player.PlayerInput))

if playerInputComp == nil then
    CS.UnityEngine.Debug.LogError("Player Error: 无法获取到 PlayerInput 脚本组件")
    return
end

local playerTransformComp = playerObejct:GetComponent(typeof(CS.UnityEngine.Transform))
if playerTransformComp == nil then
    CS.UnityEngine.Debug.LogError("PlayerError: 无法获取玩家对象 Transform 组件")
    return
end

-- 读取玩家 InputAction 列表
local _inputActionList = playerInputComp.playerInputActions

if _inputActionList == nil then
    CS.UnityEngine.Debug.LogError("Player Error: 无法获取到 PlayerInput.playerInputActions")
    return
end

local playerMoveComp = playerObejct:GetComponent(typeof(CS.GameFramework.Character.MoveComponent)) -- 获取玩家移动组件

-- 获取玩家属性
local _maxMoveSpeed = playerMoveComp:GetMaxMoveSpeed()
local _minMoveSpeed = playerMoveComp:GetMinMoveSpeed()
local _currentMoveSpeed = playerMoveComp:GetCurrentMoveSpeed()
local _targetSpeed = 0

-- 获取玩家行为
local MoveAction = playerInputComp:GetAction("Player" , "PlayerMove")

-- 行为绑定
function BindActions()
    local SprintAction = playerInputComp:GetAction("Player" , "PlayerSprint")
    playerInputComp:RegisterStarted(SprintAction , function ()
        Sprint(_maxMoveSpeed)
    end)
    playerInputComp:RegisterCanceled(SprintAction , function ()
        EndSprint(_minMoveSpeed)
    end)
end

-- 玩家行为逻辑
-- 移动
function Move(value , speed)
    local moveDirection = CS.UnityEngine.Vector3(value.x , 0 , value.y)

    playerTransformComp.position = 
    playerTransformComp.position + CS.UnityEngine.Time.deltaTime * speed * moveDirection
end

function Sprint(targetSpeed)
    _targetSpeed = targetSpeed
end

function EndSprint(targetSpeed)
    _targetSpeed = targetSpeed
end

-- 跳跃
function Jump()
    
end

-- 下蹲
function Crouch(targetSpeed)
    _targetSpeed = targetSpeed
end

-- 攻击
function Attack()
    
end

function Aim(targetSpeed)
    _targetSpeed = targetSpeed
end

-- 交互
function Interact()
    
end
