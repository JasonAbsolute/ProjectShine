using Godot;

/// <summary>SMS 269: TBPHeadHit -- Petey Piranha's head hit actor (300 x 500 at col_head), the body FLUDD's drops meet: SmsWaterDrops' ray finds this
/// AnimatableBody3D and calls <see cref="SmsSprayedByWater"/>; the boss decides (the MOUTH window, the angle). On the spray-only layer (the hidden
/// coins' <see cref="SmsHiddenCoin.HideLayer"/>, layer 8 -- the drops' ray mask is Mario's mask plus that layer, the convention of the gate keepers,
/// the launchers and King Boo's hit body), so Mario (mask 1 + 3) walks through it -- the bite is the boss's own check. Moved to the col_head bone
/// every physics frame by SmsBossPakkun.FollowBones.</summary>
public partial class SmsBossPakkunHead : AnimatableBody3D, ISmsSprayTarget
{
    public SmsBossPakkun Boss;
    /// <summary>On: the body goes on the spray-only layer (the hidden coins' HideLayer) with no mask at _Ready, whatever the scene says.</summary>
    [Export] public bool AutoLayer = true;
    /// <summary>Drops that met the head (spent whatever the state).</summary>
    public int Hits { get; private set; }

    public override void _Ready()
    {
        if (AutoLayer) { CollisionLayer = SmsHiddenCoin.HideLayer; CollisionMask = 0; }
        SyncToPhysics = false;
        Boss ??= GetParentOrNull<SmsBossPakkun>();
    }

    public bool SmsSprayedByWater(Vector3 hitPos)
    {
        Hits++;
        return Boss != null && Boss.HeadSprayed(hitPos);
    }
}
