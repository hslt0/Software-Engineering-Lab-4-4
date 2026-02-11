using LightHTML;

// 1. Image from network
var networkImage = new ImageNode("https://example.com/image.png");
Console.WriteLine(networkImage.OuterHtml);
Console.WriteLine(networkImage.LoadImage());

// 2. Image from file system
var fileImage = new ImageNode("C:/images/local.png");
Console.WriteLine(fileImage.OuterHtml);
Console.WriteLine(fileImage.LoadImage());

// 3. Manually setting strategy
var manualImage = new ImageNode("unknown_source.png");
// Default might be file system if it doesn't start with http
Console.WriteLine($"Default strategy result: {manualImage.LoadImage()}");

// Force network strategy
manualImage.SetStrategy(new NetworkImageLoadingStrategy());
Console.WriteLine($"Forced network strategy result: {manualImage.LoadImage()}");
