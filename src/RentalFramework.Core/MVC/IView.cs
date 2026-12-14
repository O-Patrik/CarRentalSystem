namespace RentalFramework.Core.MVC;

public interface IView<in TModel>
{
    void Render(TModel model);
}
