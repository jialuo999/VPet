using Avalonia.Controls;
using Avalonia.Threading;

namespace VPet_Simulator.MutiPlatform;

public partial class MainWindow
{
    private InputMethodTestTalkBox? inputMethodTest;
    private Control? inputMethodTestPrevious;
    private bool inputMethodTestPreviousVisible;

    private void ToggleInputMethodTest()
    {
        if (inputMethodTest != null)
        {
            CloseInputMethodTest();
            return;
        }

        var toolbar = Main.ToolBar!;
        toolbar.Hide();
        // Preserve the selected chat control without changing the saved chat mode.
        inputMethodTestPrevious = TalkBox ?? TalkBoxCurr?.This;
        if (inputMethodTestPrevious != null)
        {
            inputMethodTestPreviousVisible = inputMethodTestPrevious.IsVisible;
            inputMethodTestPrevious.IsVisible = false;
        }

        var test = new InputMethodTestTalkBox(this, CloseInputMethodTest);
        inputMethodTest = test;
        toolbar.MainGrid.Children.Add(test);
        Dispatcher.UIThread.Post(() =>
        {
            if (inputMethodTest != test)
                return;
            toolbar.Show();
            test.tbTalk.Focus();
        });
    }

    private void CloseInputMethodTest()
    {
        if (inputMethodTest == null)
            return;

        Main.ToolBar!.MainGrid.Children.Remove(inputMethodTest);
        inputMethodTest = null;
        if (inputMethodTestPrevious != null)
            inputMethodTestPrevious.IsVisible = inputMethodTestPreviousVisible;
        inputMethodTestPrevious = null;
    }
}
