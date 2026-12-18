using Avalonia.Controls;
using Avalonia.Threading;
using System;
using VPet_Simulator.Windows.Interface;

namespace VPet_Simulator.MutiPlatform;

internal sealed class InputMethodTestTalkBox : TalkBox
{
    public InputMethodTestTalkBox(MainWindow mw, Action close) : base(mw)
    {
        tbTalk.PlaceholderText = "输入法测试（不联网）";
        var exit = new Button
        {
            Content = "退出输入法测试",
            FontSize = 18,
            Margin = new Avalonia.Thickness(0, 5, 0, 0)
        };
        exit.Click += (_, _) => close();
        PublicGrid.Children.Add(exit);
    }

    public override string APIName => "输入法测试";

    public override void Responded(string text)
    {
        Dispatcher.UIThread.Post(() => MW.Main.SayRnd(text, true));
    }

    public override void Setting()
    {
    }
}
