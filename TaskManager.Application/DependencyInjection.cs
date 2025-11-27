using Microsoft.Extensions.DependencyInjection;

namespace TaskManager.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // فعلاً چیزی برای DI نداریم
        // ولی در ادامه Validatorها، Handlerها و Mappingها را اینجا ثبت می‌کنیم

        return services;
    }
}
