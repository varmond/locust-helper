namespace Company.Helpers
{
    public enum MessageType
    {
        WaitListShiftAlert,
        DeclinedShiftAlert,
        SlashCommandUpdate,
        SlashCommandHelp,
        SlashCommandError,
        SlashCommandInfo,
        SlashCommandInitialResponse,
        InteractiveDropdown,
        UpdateResponse,
        CleanUpAfterAction
    }
}