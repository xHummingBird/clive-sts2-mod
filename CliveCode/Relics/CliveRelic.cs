using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Clive.CliveCode.Character;
using Clive.CliveCode.Extensions;
using Godot;

namespace Clive.CliveCode.Relics;

[Pool(typeof(CliveRelicPool))]
public abstract class CliveRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}