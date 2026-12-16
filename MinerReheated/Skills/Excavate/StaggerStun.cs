using EntityStates;
using RoR2;

namespace MinerReheated.Skills.Excavate;

public class StaggerStun : StunState, SetStateOnHurt.ICustomState
{
    public void SetCustomInfo(SetStateOnHurt.CustomStateInfo info) => stunDuration = info.duration;
}
