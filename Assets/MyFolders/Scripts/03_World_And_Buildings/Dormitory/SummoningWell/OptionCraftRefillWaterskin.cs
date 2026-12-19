using UnityEngine;

public class OptionCraftRefillWaterskin : InteractionOptionBase {
    public override string CategoryName { get { return "Twórz"; } }
    public override string OptionLabel { get { return "Uzupe³nij buk³ak wod¹"; } }
    public override int SortOrder { get { return 1; } }

    public override string ExecuteOption(MageController player, MageStats stats)
    {
        return "Uzupe³niono buk³ak wod¹.";
    }
}