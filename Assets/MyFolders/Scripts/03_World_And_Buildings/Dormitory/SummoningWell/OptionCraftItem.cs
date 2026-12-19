using UnityEngine;

public class OptionCraftItem : InteractionOptionBase {
    public override string CategoryName { get { return "Twórz"; } }
    public override string OptionLabel { get { return "Przedmiot"; } }
    public override int SortOrder { get { return 2; } }

    public override string ExecuteOption(MageController player, MageStats stats)
    {
        return "Stworzono przedmiot.";
    }
}