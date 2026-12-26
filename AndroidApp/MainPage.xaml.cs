namespace AndroidApp;

public partial class MainPage : ContentPage
{
	private int _count;

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnCounterClicked(object sender, EventArgs e)
	{
		_count++;
		CounterLabel.Text = _count == 1 ? "1 clic" : $"{_count} clics";
	}
}
