using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class CreateUser : ICommand
{
    private UserRegistry _userReg;

    public CreateUser()
    {
        _userReg = UserRegistry.GetInstance();
    }

    public void Execute()
    {
        throw new NotImplementedException();
    }
}