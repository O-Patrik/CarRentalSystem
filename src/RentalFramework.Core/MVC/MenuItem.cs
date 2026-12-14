namespace RentalFramework.Core.MVC;

public sealed record MenuItem(
    string Key,
    string Label,
    Action Execute
);
