using UnityEngine;

public class OptionSummonSchedule : InteractionOptionBase {
    public override string CategoryName { get { return "Przyzwij"; } }
    public override string OptionLabel { get { return "Plan zajêæ"; } }
    public override int SortOrder { get { return 3; } }

    public override string ExecuteOption(MageController player, MageStats stats)
    {
        return "Przyzwano aktualny plan zajêæ Akademii.";
    }
}