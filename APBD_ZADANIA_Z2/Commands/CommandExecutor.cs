namespace APBD_ZADANIA_Z2.Commands;

public class CommandExecutor
{
    public void Start(ICommand command)
    {
        command.Execute();
    }
}