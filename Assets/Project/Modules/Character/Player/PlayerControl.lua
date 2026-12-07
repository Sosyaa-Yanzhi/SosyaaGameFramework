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
    Player.CurrentMoveSpeed = CS.UnityEngine.Mathf.Lerp(Player.CurrentMoveSpeed , Player.TargetSpeed , Player.DeltaSpeed)
    local moveValue = Player.Input:ReadVector2(Player.MoveAction);
    Player.Move(moveValue , Player.CurrentMoveSpeed)
end