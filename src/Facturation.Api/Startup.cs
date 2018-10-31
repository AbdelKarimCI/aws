using System;
using System.Collections.Generic;
using Facturation.Data;
using Facturation.Infrastructure;
using Facturation.Infrastructure.DependencyInjection;
using Facturation.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Facturation.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IHostingEnvironment environment)
        {
            Configuration = configuration;
            Environment = environment;
        }

        public IConfiguration Configuration { get; }
        private IHostingEnvironment Environment { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(Configuration);
            services.AddAwsInfrastructure(Configuration);

            ConfigureCaching(services);
            ConfigureAuthentication(services);

            services.AddResponseCaching();
            services.AddResponseCompression();
            services.AddHealthChecks();
            services.AddMvc(options =>
            {
                options.CacheProfiles.Add("Default30", new CacheProfile { Duration = 30 });
            }).SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddScoped<ClientRepository>(_ => RepositoryFactory.CreateClientRepository());
            services.AddScoped<ProduitRepository>(_ => RepositoryFactory.CreateProduitRepository());
            services.AddScoped<FactureRepository>(_ => RepositoryFactory.CreateFactureRepository());
            services.AddScoped<DetailFactureRepository>(_ => RepositoryFactory.CreateDetailRepository());
        }

        public void Configure(IApplicationBuilder app, ILoggerFactory loggerFactory)
        {
            loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            loggerFactory.AddDebug();

            InitializeAwsResources(app.ApplicationServices);
            ConfigureRepositoryFactory(app.ApplicationServices);

            if (Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseResponseCompression();
            app.UseResponseCaching();
            app.UseAuthentication();
            app.UseHealthChecks("/health");
            app.UseMvc();
        }

        private void ConfigureCaching(IServiceCollection services)
        {
            string redisConnection = Configuration["AWS:RedisEndpoint"] ?? Configuration["AWS_REDIS_ENDPOINT"];
            if (!string.IsNullOrEmpty(redisConnection))
            {
                services.AddDistributedRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = "facturation:";
                });
            }
            else
            {
                services.AddDistributedMemoryCache();
            }
        }

        private void ConfigureAuthentication(IServiceCollection services)
        {
            string clientId = Configuration["AWS:CognitoClientId"] ?? Configuration["AWS_COGNITO_CLIENT_ID"];
            string authority = Configuration["AWS:CognitoAuthority"] ?? Configuration["AWS_COGNITO_AUTHORITY"];
            string clientSecret = Configuration["AWS:CognitoClientSecret"] ?? Configuration["AWS_COGNITO_CLIENT_SECRET"];

            if (!string.IsNullOrEmpty(clientId) && !string.IsNullOrEmpty(authority))
            {
                services
                    .AddAuthentication(options =>
                    {
                        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
                    })
                    .AddCookie()
                    .AddOpenIdConnect(options =>
                    {
                        options.ClientId = clientId;
                        options.ClientSecret = clientSecret;
                        options.Authority = authority.TrimEnd('/');
                        options.ResponseType = "code";
                        options.UseTokenLifetime = true;
                        options.SaveTokens = true;
                    });
            }
            else
            {
                services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie();
            }
        }

        private void ConfigureRepositoryFactory(IServiceProvider serviceProvider)
        {
            var options = new FacturationOptions();
            Configuration.GetSection("Facturation").Bind(options);

            if (string.IsNullOrEmpty(options.Provider))
            {
                options.Provider = Configuration["FACTURATION_PROVIDER"];
            }

            if (string.IsNullOrEmpty(options.Database))
            {
                options.Database = Configuration["FACTURATION_DBNAME"];
            }

            if (string.IsNullOrEmpty(options.ConnectionString))
            {
                options.ConnectionString = Configuration["FACTURATION_CONNECTIONSTRING"];
            }

            if (string.IsNullOrEmpty(options.ConnectionString) && !string.IsNullOrEmpty(options.ConnectionStringSecretName))
            {
                ISecretProvider secretProvider = serviceProvider.GetService<ISecretProvider>();
                if (secretProvider != null)
                {
                    options.ConnectionString = secretProvider.GetSecretAsync(options.ConnectionStringSecretName).GetAwaiter().GetResult();
                }
            }

            if (string.Equals(options.Provider, "InMemory", StringComparison.OrdinalIgnoreCase))
            {
                string databaseName = string.IsNullOrEmpty(options.Database) ? "Facturation" : options.Database;
                RepositoryFactory.ConfigureInMemory(databaseName);
                return;
            }

            if (string.IsNullOrEmpty(options.ConnectionString))
            {
                throw new InvalidOperationException("Configurer Facturation:ConnectionString ou Facturation:Provider=InMemory.");
            }

            RepositoryFactory.Configure(options.ConnectionString);
        }

        private static void InitializeAwsResources(IServiceProvider serviceProvider)
        {
            IEnumerable<IAwsInitializable> initializables = serviceProvider.GetServices<IAwsInitializable>();
            foreach (IAwsInitializable initializable in initializables)
            {
                initializable.InitializeAsync().GetAwaiter().GetResult();
            }
        }
    }
}
