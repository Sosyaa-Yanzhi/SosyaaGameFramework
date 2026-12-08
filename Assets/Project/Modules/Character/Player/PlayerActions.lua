-- 玩家全局状态：由 InitializePlayer 初始化，并供行为函数共享。
local Player = {
    -- 组件
    GameObject = nil,
    Input = nil,
    Transform = nil,
    InputActions = nil,
    Controller = nil,
    PlayerController = nil,
    MoveAction = nil,
    DataSO = nil,
    
    -- 水平移动
    MaxMoveSpeed = 5,
    MinMoveSpeed = 2,
    CurrentHorizontalSpeed = 0,
    TargetSpeed = 0,
    DeltaSpeed = 0.9,

    -- 垂直移动
    CurrentVerticalSpeed = 0,
    IsGrounded = false,
    JumpSpeed = 2,
    Gravity = -9.81,

    -- 动画组件
    Animator = nil,

    IsAiming = false,

    -- Crouch 动画参数
    BodyHeight = 1,
    TargetBodyHieght = 1,
    IsCrouching = false
}

function Player.InitializePlayer()
    -- 各项组件初始化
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

    Player.PlayerController = Player.GameObject:GetComponent(typeof(CS.GameFramework.Character.Player.PlayerController))
    if Player.PlayerController == nil then
        error("Player Error: 无法获取到 PlayerController 组件")
    end

    Player.DataSO = Player.PlayerController.playerDataSO
    if Player.DataSO == nil then
        error("Player Error: lua脚本无法获取 PlayerController.playerDataSO")
    end

    Player.Animator = Player.GameObject:GetComponentInChildren(typeof(CS.UnityEngine.Animator))
    if Player.Animator == nil then
        CS.UnityEngine.Debug.LogWarning("Player Warning: 无法获取 Animator 组件")
    end

    -- 基础运动初始化
    Player.MoveAction = Player.Input:GetAction("Player", "PlayerMove")
    if Player.MoveAction == nil then
        error("Player Error: 无法获取到 Player/PlayerMove InputAction")
    end

    -- 各项数值初始化
    Player.MaxMoveSpeed = Player.DataSO.maxMoveSpeed
    Player.MinMoveSpeed = Player.DataSO.minMoveSpeed
    Player.DeltaSpeed = Player.DataSO.deltaSpeed
    Player.TargetSpeed = 0
    Player.CurrentHorizontalSpeed = 0

    CS.UnityEngine.Debug.Log("MaxSpeed:"..Player.MaxMoveSpeed.."\nMinSpeed:"..Player.MinMoveSpeed)
end

-- 绑定角色Action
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
    
    local JumpAction = Player.Input:GetAction("Player" , "PlayerJump")
    if JumpAction == nil then
        error("Player Error: 无法获取 PlayerJump Action")
    end
    Player.Input:RegisterStarted(JumpAction , function()
        Player.Jump()
    end)

    local CrouchAction = Player.Input:GetAction("Player" , "PlayerCrouch")
    if CrouchAction == nil then
        error("Player Error: 无法获取 PlayerCrouch Action")
    end
    Player.Input:RegisterStarted(CrouchAction , function()
        Player.Crouch()
    end)

    local AimAction = Player.Input:GetAction("Player" , "PlayerAim")
    if AimAction == nil then
        error("Player Error: 无法获取 PlayerAim Action")
    end
    Player.Input:RegisterActionCallback(AimAction , function ()
        Player.Aim()
    end)
end

-- 玩家移动行为
function Player.Move(value, horizontalSpeed)
    local deltaTime = CS.UnityEngine.Time.deltaTime
    
    -- 水平位移
    local direction = CS.UnityEngine.Vector3(value.x , 0 , value.y)
    local horizontal = direction * horizontalSpeed * deltaTime

    if Player.IsGrounded and Player.CurrentVerticalSpeed < 0 then
        Player.CurrentVerticalSpeed = -2 -- 向下小速度防止悬空
    end

    -- 重力累加
    Player.CurrentVerticalSpeed = Player.CurrentVerticalSpeed + Player.Gravity * deltaTime
    local vertical = CS.UnityEngine.Vector3(0 , Player.CurrentVerticalSpeed * deltaTime , 0)

    -- 执行一次Move
    local flags = Player.Controller:Move(horizontal + vertical)

    -- 着地检测
    Player.IsGrounded = (flags == CS.UnityEngine.CollisionFlags.Below)
    if Player.IsGrounded and Player.CurrentVerticalSpeed < 0 then
        Player.CurrentVerticalSpeed = 0
    end
end


-- Player Action 玩家动作（仅进行数据修改，实际动画显示在其他处）
function Player.Sprint(targetHorizontalSpeed)
    Player.TargetSpeed = targetHorizontalSpeed
end

function Player.EndSprint(targetHorizontalSpeed)
    Player.TargetSpeed = targetHorizontalSpeed
end

function Player.Jump()
    if Player.IsGrounded then
        Player.CurrentVerticalSpeed = Player.JumpSpeed
        Player.IsGrounded = false
    end
end

function Player.Crouch()
    if Player.IsCrouching == true then
        Player.TargetBodyHieght = 1
        Player.IsCrouching = false
    else
        Player.TargetBodyHieght = 0
        Player.IsCrouching = true
    end
end

function Player.Attack()
end

function Player.Aim()
    if Player.IsAiming == true then
        Player.IsAiming = false
    else
        Player.IsAiming = true
    end
end

function Player.Interact()
end


-- Player Animation 玩家动画（通过调用移动相关数据，控制动画状态机）
function Player.ApplyMoveAnimation(speed_x , speed_y)
    Player.Animator:SetFloat("Speed_x" , speed_x)
    Player.Animator:SetFloat("Speed_y" , speed_y)
end

function Player.ApplyAimingAnimation(aimingState)
    Player.Animator:SetBool("isAiming" , aimingState)
end

function Player.ApplyCrouchAnimation(bodyHeight)
    Player.Animator:SetFloat("BodyHeight" , bodyHeight)
end

return Player
