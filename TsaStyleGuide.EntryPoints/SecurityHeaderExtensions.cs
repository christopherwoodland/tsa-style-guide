namespace TsaStyleGuide.EntryPoints
{
    public static class SecurityHeaderExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app, Action<SecurityHeaderOptions> configureOptions = null)
        {
            var options = new SecurityHeaderOptions();
            configureOptions?.Invoke(options);

            return app.Use(async (context, next) =>
            {
                if (options.UseHsts)
                {
                    context.Response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
                }

                if (options.UseXContentTypeOptions)
                {
                    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
                }

                if (options.UseXFrameOptions)
                {
                    context.Response.Headers.Append("X-Frame-Options", "DENY");
                }

                if (options.UseXXssProtection)
                {
                    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
                }

                if (options.UseReferrerPolicy)
                {
                    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
                }

                if (options.UseCsp)
                {
                    context.Response.Headers.Append(
                        "Content-Security-Policy",
                        "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; font-src 'self'; connect-src 'self'");
                }

                await next();
            });
        }
    }

    public class SecurityHeaderOptions
    {
        public bool UseHsts { get; set; } = false;
        public bool UseXContentTypeOptions { get; set; } = true;
        public bool UseXFrameOptions { get; set; } = true;
        public bool UseXXssProtection { get; set; } = true;
        public bool UseReferrerPolicy { get; set; } = true;
        public bool UseCsp { get; set; } = false;

        public SecurityHeaderOptions AddDefaultSecurityHeaders()
        {
            UseHsts = true;
            UseXContentTypeOptions = true;
            UseXFrameOptions = true;
            UseXXssProtection = true;
            UseReferrerPolicy = true;
            return this;
        }
    }
}
