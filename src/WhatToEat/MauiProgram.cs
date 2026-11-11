namespace Recipes
{
    public class MauiProgram
    {
        /// <param name="platform">Extra setup from the host that creates the app (the MauiWeb web host passes UseMauiWeb).</param>
	public static MauiApp CreateMauiApp(Action<MauiAppBuilder>? platform = null)
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureMauiHandlers(_ =>
                {
                    Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler.Mapper.AppendToMapping("KeyboardAccessibleCollectionView", (handler, view) =>
                    {
#if WINDOWS
                        handler.PlatformView.SingleSelectionFollowsFocus = false;
#endif
                    });
                });

            platform?.Invoke(builder);

            return builder.Build();
        }
    }
}
