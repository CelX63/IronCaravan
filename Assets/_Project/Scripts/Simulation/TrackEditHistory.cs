using Game.Collections;

namespace Game.Simulation
{
    public sealed class TrackEditHistory
    {
        private const int InitialCapacity = 64;

        private readonly ArrayStack<IEditorCommand> _undo = new(InitialCapacity);
        private readonly ArrayStack<IEditorCommand> _redo = new(InitialCapacity);

        public void Do(IEditorCommand command)
        {
            command.Execute();
            _undo.Push(command);
            _redo.Clear();
        }

        public void Undo()
        {
            if (!_undo.TryPop(out IEditorCommand command))
                return;
            command.Undo();
            _redo.Push(command);
        }

        public void Redo()
        {
            if (!_redo.TryPop(out IEditorCommand command))
                return;
            command.Execute();
            _undo.Push(command);
        }
    }
}
