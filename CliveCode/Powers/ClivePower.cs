using BaseLib.Abstracts;
using BaseLib.Extensions;
using Clive.CliveCode.Extensions;
using Godot;

namespace Clive.CliveCode.Powers;

public abstract class ClivePower : CustomPowerModel
{
    //Loads from Clive/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}