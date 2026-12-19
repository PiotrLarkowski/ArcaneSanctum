using UnityEngine;

public abstract class InteractionOptionBase : MonoBehaviour {
    public virtual string CategoryName { get { return "Twórz"; } }
    public virtual string OptionLabel { get { return "Opcja"; } }
    public virtual int SortOrder { get { return 0; } }
    public virtual bool CloseMenuAfterUse { get { return true; } }

    public abstract string ExecuteOption(MageController player, MageStats stats);
}