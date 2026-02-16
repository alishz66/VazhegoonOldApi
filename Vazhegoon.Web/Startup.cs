using AutoMapper;
using LoggerService.Infra;
using LoggerService.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.SpaServices.ReactDevelopmentServer;
using NLog;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Mapper;
using Vazhegoon.Business.Services;
using Vazhegoon.DAL.Contexts;
using Vazhegoon.DAL.Infra;
using Vazhegoon.DAL.Interop.Interfaces;
using Vazhegoon.DAL.Repositories;
using Vazhegoon.Infra.Extensions;
using Vazhegoon.Web.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using Vazhegoon.Infra.Models.GameHub;
using Microsoft.AspNetCore.Http;
using System;
using Vazhegoon.Bot;
using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.SignalR;
using Vazhegoon.Common.Hubs;
using Vazhegoon.Common;

namespace Vazhegoon.Web
{

    public class Startup
    {
        public static IServiceProvider __serviceProvider;
        public Startup(IConfiguration configuration)
        {
            LogManager.LoadConfiguration(string.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            Statics.OnlineUserGames = new List<OnlineUserGame>();
            Statics.OnlineUserRequestedGames = new List<OnlineUserGame>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<ILoggerManager, LoggerManager>();
            services.AddCors();
            services.AddSignalR(hubOption =>
            {
                hubOption.EnableDetailedErrors = true;
                hubOption.ClientTimeoutInterval = TimeSpan.FromSeconds(120);
                hubOption.KeepAliveInterval = TimeSpan.FromSeconds(5);
            });
            services.AddMvc()
                .AddNewtonsoftJson(
                    options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                ).AddMvcOptions(op => op.EnableEndpointRouting = false)
                .SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

            services.AddDbContext<VazhegoonDbContext>(options =>
            {
                options.UseSqlServer(Connection.GetMainConnectionString());
            });
            services.AddScoped<IBotHelper, BotHelper>();
            services.AddScoped<IBotGame, BotGame>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IGameService, GameService>();
            services.AddScoped<IBotService, BotService>();
            services.AddScoped<IWordService, WordService>();
            services.AddScoped<IFreeCoinService, FreeCoinService>();
            services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            services.AddScoped(typeof(IGameRepository), typeof(GameRepository));
            services.AddScoped(typeof(IWordRepository), typeof(WordRepository));
            services.AddScoped(typeof(IFreeCoinRepository), typeof(FreeCoinRepository));

            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new EntityToModelProfile());
                mc.AddProfile(new ModelToEntityProfile());
            });
            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            // In production, the React files will be served from this directory
            services.AddSpaStaticFiles(configuration =>
            {
                configuration.RootPath = "ClientApp/build";
            });
            var appSettingsSection = Configuration.GetSection("AppSettings");
            services.Configure<AppSettings>(appSettingsSection);
            // configure jwt authentication
            var appSettings = appSettingsSection.Get<AppSettings>();
            Connection.SetConnectionString(appSettings.MainConnection);
            var key = Encoding.ASCII.GetBytes(appSettings.Secret);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var userService = context.HttpContext.RequestServices.GetRequiredService<IUserService>();
                        var userId = int.Parse(context.Principal.FindFirst("UserId").Value);
                        //var user = userService.GetByIdAsync(userId);
                        //if (user.Result.Id == 0)
                        //{
                        //    // return unauthorized if user no longer exists
                        //    context.Fail("User Unauthorized");
                        //}
                        return Task.CompletedTask;
                    }
                };
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

        }

        private void BotHelper_Connected(object sender, BotHelper.BotConnectedEventArg e)
        {
            var _logger = __serviceProvider.GetService<ILoggerManager>();
            //if (Statics.OnlineUserGames.Any(u => u.UserId == e.BotId && u.GameRequestId == e.GameId))
            //{
            //    Statics.OnlineUserGames.Remove(Statics.OnlineUserGames.FirstOrDefault(u => u.UserId == e.BotId && u.GameRequestId == e.GameId));
            //}

            //Statics.OnlineUserGames.Add(new OnlineUserGame()
            //{
            //    GameRequestId = e.GameId,
            //    SConnectionId = e.BotId,
            //    UserId = e.BotId
            //});
            //var opp = Statics.OnlineUserRequestedGames.FirstOrDefault(u => u.GameRequestId == e.GameId);
            //try
            //{
            //    if (opp != null)
            //    {
            //        var hubContext = __serviceProvider.GetService<IHubContext<GameHub>>();
            //        hubContext.Clients.Client(opp.SConnectionId).SendAsync("clStartGame");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogBot("Bot_Connected Event", ex.Message);
            //}
            //CheckUserIsConnect(e.BotId, e.GameId, e.StartDate);

        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IServiceProvider serviceProvider, IWebHostEnvironment env, ILoggerManager logger)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //app.ConfigureExceptionHandler(logger);
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSpaStaticFiles();
            app.UseAuthentication();
            IBotHelper botHelper = ActivatorUtilities.CreateInstance<BotHelper>(app.ApplicationServices.CreateScope().ServiceProvider);
            BotHelper.Connected += BotHelper_Connected;
            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller}/{action=Index}/{id?}");
            });
            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<GameHub>("/gameHub");
            });
            __serviceProvider = app.ApplicationServices;
            app.UseSpa(spa =>
            {
                spa.Options.SourcePath = "ClientApp";

                if (env.IsDevelopment())
                {
                    spa.UseReactDevelopmentServer(npmScript: "start");
                }
            });
        }
    }
}
