using Microsoft.Maui.Controls;

namespace Sample;

public partial class App : Application
{
    public App()
    {
        //insert modulesRegister
        //end modulesRegister

        this.InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new MainPage()) { Title = "Sample" };
    }
}
