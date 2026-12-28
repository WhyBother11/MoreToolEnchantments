namespace MoreToolEnchantments.Framework.Commands;

public interface ICommandAware
{
    public Dictionary<string, ICommand> Commands { get; set; }
}
