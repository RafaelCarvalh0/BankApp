namespace BankApp.Views.Components;

public class CustomOneButtonDialog : ContentView
{
    public CustomOneButtonDialog(string title, string message, string okText)
    {
        //Content = new Border
        //{
        //    Padding = 20,
        //    BackgroundColor = Colors.White,
        //    StrokeShape = new RoundRectangle { CornerRadius = 16 },
        //    Shadow = new Shadow { Brush = Brush.Black, Opacity = 0.2f },
        //    Content = new VerticalStackLayout
        //    {
        //        Spacing = 16,
        //        Children =
        //        {
        //            new Label { Text = title, FontSize = 18, FontAttributes = FontAttributes.Bold },
        //            new Label { Text = message, FontSize = 14 },
        //            new Button
        //            {
        //                Text = okText,
        //                BackgroundColor = Color.FromArgb("#003C71"),
        //                TextColor = Colors.White,
        //                CornerRadius = 8,
        //                Command = new Command(async () =>
        //                {
        //                    await MopupService.Instance.PopAsync();
        //                })
        //            }
        //        }
        //    }
        //};
    }
}