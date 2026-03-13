namespace MauiApp2;

public partial class NewPage1 : ContentPage
{
	public NewPage1()
	{
		InitializeComponent();
	}
	private void Picker_SelectedIndexChanged(object sender, EventArgs e)
	{
		string[] arr = ["Новое значение1", "Новое значение2", "Новое значение3", "Новое значение4"];
		Resources["pickerElement"] = arr;
	}
}