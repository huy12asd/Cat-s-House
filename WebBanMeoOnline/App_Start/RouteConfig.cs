using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebBanMeoOnline
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Product",
                url: "san-pham",
                defaults: new { controller = "Product", action = "Index", alias = UrlParameter.Optional },
                namespaces: new[] { "WebBanMeoOnline.Controllers" }
            );

            routes.MapRoute(
              name: "CheckOut",
              url: "thanh-toan",
              defaults: new { controller = "ShoppingCart", action = "CheckOut", alias = UrlParameter.Optional },
              namespaces: new[] { "WebBanMeoOnline.Controllers" }
          );
            routes.MapRoute(
       name: "vnpay_return",
       url: "vnpay_return",
       defaults: new { controller = "ShoppingCart", action = "VnpayReturn", alias = UrlParameter.Optional },
       namespaces: new[] { "WebBanHangOnline.Controllers" }
   );

            routes.MapRoute(
              name: "ShoppingCart",
              url: "gio-hang",
              defaults: new { controller = "ShoppingCart", action = "Index", alias = UrlParameter.Optional },
              namespaces: new[] { "WebBanMeoOnline.Controllers" }
          );
            routes.MapRoute(
                name: "CategoryProduct",
                url: "danh-muc-san-pham/{alias}-{id}",
                defaults: new { controller = "Product", action = "ProductCategory", id = UrlParameter.Optional },
                namespaces: new[] { "WebBanMeoOnline.Controllers" }
            );
          

            routes.MapRoute(
               name: "trang-chu",
               url: "trang-chu",
               defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
               namespaces: new[] { "WebBanMeoOnline.Controllers" }
           );

            routes.MapRoute(
               name: "detailProduct",
               url: "chi-tiet/{alias}-p{id}",
               defaults: new { controller = "Product", action = "Detail", alias   = UrlParameter.Optional },
               namespaces: new[] { "WebBanMeoOnline.Controllers" }
           );

            routes.MapRoute(
                name: "DetailNew",
                url: "{alias}-n{id}",
                defaults: new { controller = "New", action = "Detail", id = UrlParameter.Optional },
                namespaces: new[] { "WebBanHangOnline.Controllers" }
            );
            routes.MapRoute(
               name: "tin-tuc",
               url: "tin-tuc",
               defaults: new { controller = "New", action = "Index", id = UrlParameter.Optional },
               namespaces: new[] { "WebBanMeoOnline.Controllers" }
           );
            routes.MapRoute(
              name: "lien-he",
              url: "lien-he",
              defaults: new { controller = "Contact", action = "Index", id = UrlParameter.Optional },
              namespaces: new[] { "WebBanMeoOnline.Controllers" }
          );
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] {"WebBanMeoOnline.Controllers"}
            );
           
        }
    }
}
