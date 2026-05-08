using System;
using System.Collections.Generic;

// Command interface
interface ICommand
{
    void Execute();
    void Undo();
    string Description { get; }
}

// Text editor
class TextEditor
{
    private string text = "";

    public string Text => text;

    public void InsertText(string s, int pos)
    {
        text = text[..pos] + s + text[pos..];
    }

    public void DeleteText(int pos, int length)
    {
        text = text[..pos] + text[(pos + length)..];
    }

    public void Print() => Console.WriteLine($"  Text: \"{text}\"");
}

// Concrete commands
class InsertCommand : ICommand
{
    private TextEditor editor;
    private string textToInsert;
    private int position;

    public string Description => $"Insert '{textToInsert}' at {position}";

    public InsertCommand(TextEditor editor, string text, int pos)
    {
        this.editor = editor;
        textToInsert = text;
        position = pos;
    }

    public void Execute() => editor.InsertText(textToInsert, position);
    public void Undo() => editor.DeleteText(position, textToInsert.Length);
}

class DeleteCommand : ICommand
{
    private TextEditor editor;
    private int position, length;
    private string deletedText;

    public string Description => $"Delete {length} chars at {position}";

    public DeleteCommand(TextEditor editor, int pos, int len)
    {
        this.editor = editor;
        position = pos;
        length = len;
    }

    public void Execute()
    {
        deletedText = editor.Text.Substring(position, length);
        editor.DeleteText(position, length);
    }

    public void Undo() => editor.InsertText(deletedText, position);
}

// Command history (undo/redo)
class CommandHistory
{
    private Stack<ICommand> undoStack = new Stack<ICommand>();
    private Stack<ICommand> redoStack = new Stack<ICommand>();

    public void Execute(ICommand command)
    {
        command.Execute();
        undoStack.Push(command);
        redoStack.Clear();
        Console.WriteLine($"  Executed: {command.Description}");
    }

    public void Undo()
    {
        if (undoStack.Count == 0) { Console.WriteLine("  Nothing to undo."); return; }
        ICommand cmd = undoStack.Pop();
        cmd.Undo();
        redoStack.Push(cmd);
        Console.WriteLine($"  Undone: {cmd.Description}");
    }

    public void Redo()
    {
        if (redoStack.Count == 0) { Console.WriteLine("  Nothing to redo."); return; }
        ICommand cmd = redoStack.Pop();
        cmd.Execute();
        undoStack.Push(cmd);
        Console.WriteLine($"  Redone: {cmd.Description}");
    }
}

class CommandPattern
{
    static void Main()
    {
        TextEditor editor = new TextEditor();
        CommandHistory history = new CommandHistory();

        Console.WriteLine("=== Text Editor with Undo/Redo ===\n");

        history.Execute(new InsertCommand(editor, "Hello", 0));
        editor.Print();

        history.Execute(new InsertCommand(editor, " World", 5));
        editor.Print();

        history.Execute(new InsertCommand(editor, "!", 11));
        editor.Print();

        Console.WriteLine("\nUndo:");
        history.Undo();
        editor.Print();

        history.Undo();
        editor.Print();

        Console.WriteLine("\nRedo:");
        history.Redo();
        editor.Print();

        Console.WriteLine("\nDelete 'World':");
        history.Execute(new DeleteCommand(editor, 6, 5));
        editor.Print();

        Console.WriteLine("\nUndo delete:");
        history.Undo();
        editor.Print();
    }
}
