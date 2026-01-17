namespace CruzCli.Commands;

interface ICommand
{
    Task ExecuteAsync(string[] args);
}