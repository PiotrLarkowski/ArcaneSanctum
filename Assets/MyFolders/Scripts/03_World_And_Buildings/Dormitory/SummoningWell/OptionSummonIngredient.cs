using UnityEngine;

public class OptionSummonIngredient : InteractionOptionBase {
    public override string CategoryName { get { return "Przyzwij"; } }
    public override string OptionLabel { get { return "Sk³adnik"; } }
    public override int SortOrder { get { return 2; } }

    public override string ExecuteOption(MageController player, MageStats stats)
    {
        return "Przyzwano sk³adnik alchemiczny.";
    }
}