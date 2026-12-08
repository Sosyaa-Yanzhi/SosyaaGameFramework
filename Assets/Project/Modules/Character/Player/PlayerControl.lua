-- PlayerControl : 控制玩家动作执行实际及顺序，为执行中枢
local Player = require "PlayerActions"

function OnPlayerEnable()
    Player.InitializePlayer()
    Player.BindActions()

    Player.TargetSpeed = Player.MinMoveSpeed
    CS.UnityEngine.Debug.Log("TargetSpeed after onEnable():"..Player.TargetSpeed)
end

function OnPlayerDisable()
    
end

function OnUpdate()
    local smoothingFactor = Player.DeltaSpeed * CS.UnityEngine.Time.deltaTime
    Player.CurrentHorizontalSpeed = CS.UnityEngine.Mathf.Lerp(Player.CurrentHorizontalSpeed , Player.TargetSpeed , smoothingFactor)
    local moveValue = Player.Input:ReadVector2(Player.MoveAction)
    Player.Move(moveValue , Player.CurrentHorizontalSpeed)

    -- 玩家动画控制
    local speed_x = Player.CurrentHorizontalSpeed * moveValue.x
    local speed_y = Player.CurrentHorizontalSpeed * moveValue.y
    Player.ApplyMoveAnimation(speed_x , speed_y)

    Player.ApplyAimingAnimation(Player.IsAiming)

    Player.BodyHeight = CS.UnityEngine.Mathf.Lerp(Player.BodyHeight , Player.TargetBodyHieght , smoothingFactor)
    Player.ApplyCrouchAnimation(Player.BodyHeight)
end