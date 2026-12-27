namespace Game.Simulation
{
    public interface IEditorCommand
    {
        void Execute();
        void Undo();
    }
}
