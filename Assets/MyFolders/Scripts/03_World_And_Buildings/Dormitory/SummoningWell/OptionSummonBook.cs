using UnityEngine;

public class OptionSummonBook : InteractionOptionBase {
    public override string CategoryName { get { return "Przyzwij"; } }
    public override string OptionLabel { get { return "Ksiêgê"; } }
    public override int SortOrder { get { return 1; } }

    public override string ExecuteOption(MageController player, MageStats stats)
    {
        return "Przyzwano ksiêgê z archiwum.";
    }
}