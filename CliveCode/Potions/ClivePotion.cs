using BaseLib.Abstracts;
using BaseLib.Utils;
using Clive.CliveCode.Character;

namespace Clive.CliveCode.Potions;

[Pool(typeof(ClivePotionPool))]
public abstract class ClivePotion : CustomPotionModel;