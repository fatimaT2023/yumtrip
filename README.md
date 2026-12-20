# Yumtrip

**Open the case. Taste the world.**

Yumtrip is an online snack store designed for customers in Jordan. It brings together snacks from Asia, the Americas, Europe, and the Arab world, with an English and Arabic shopping experience.

The project builds on nopCommerce 5.00.2 with a custom storefront theme and plugins for snack discovery, saved mixes, and customer referrals.

![Yumtrip product selection in English and Arabic](project-docs/screenshots/home-products-own-pictures.jpg)

## Project overview

Yumtrip helps customers discover international snacks, choose products that match their taste, and organise their favourites for future orders. Its visual identity uses cream backgrounds, colourful product photography, rounded cards, and plum outlines.

- **Regions:** Asia, the Americas, Europe, and the Arab world.
- **Languages:** English and Arabic, including right-to-left layouts.
- **Currencies:** Jordanian dinar (JOD) and US dollar (USD).
- **Platform:** nopCommerce with a custom Yumtrip theme.

## Main features

| Feature | Customer experience |
| --- | --- |
| Product catalogue | Browse snack categories, search for products, filter by price, and view product details. |
| Snack Finder | Answer three questions about taste, region, and price per snack to find matching products. |
| Snack Buddy | Ask the Asyntai chat assistant questions and get help choosing snacks. |
| Movie Night | Explore a curated snack selection and add the bundle to the cart. |
| Saved Mixes | Create named snack lists, edit selections, and return to them later. |
| Reward points | Earn points from completed purchases and use available points toward future orders. |
| Invite Friends | Share a personal referral link, including through WhatsApp, and earn points after a referred friend's first qualifying paid and completed order. |
| Welcome discount | Offer eligible new customers a discount on their first order. |
| Virtual gift cards | Enter a recipient's details and a gift message, then redeem the activated gift card code at checkout. |
| Checkout | Review the cart, enter delivery details, and choose an available payment method. |
| Store administration | Manage products, orders, promotions, customers, and shipping settings. |

## Website screenshots

### Shop by mood

Collections help customers browse sweet snacks, spicy products, and familiar regional favourites.

![Yumtrip mood collections in English and Arabic](project-docs/screenshots/moods-desktop.jpg)

### Movie Night bundle

The bundle presents its products and combined price, with an action to add the selection to the cart.

![Movie Night snack bundle on a product page](project-docs/screenshots/movie-night-bundle.jpg)

### Snack Buddy

The storefront includes a chat assistant to help customers explore the store.

![Snack Buddy chat window on the Yumtrip storefront](project-docs/screenshots/chat-open.jpg)

## Technology

| Area | Technology |
| --- | --- |
| E-commerce platform | nopCommerce 5.00.2 |
| Application runtime | .NET 10 |
| Backend | C# and ASP.NET Core MVC |
| Views and styling | Razor, HTML, CSS, and JavaScript |
| Storefront | Custom Yumtrip theme |
| Custom plugins | Snack Finder, Saved Mixes, and Invite Friends |
| Chat assistant | Asyntai integration |
| Payment integration | PayPal Commerce in Sandbox mode for development |

## Project structure

```text
src/
  NopCommerce.sln
  Libraries/                         Core platform and application services
  Plugins/
    Nop.Plugin.Widgets.SnackFinder/   Taste, region, and price recommendations
    Nop.Plugin.Widgets.SavedMixes/    Named snack selections
    Nop.Plugin.Misc.InviteFriends/    Referral links and reward points
    Nop.Plugin.Payments.PayPalCommerce/
  Presentation/
    Nop.Web/
      Themes/Yumtrip/                Storefront views, styles, and artwork
project-docs/
  screenshots/                       Website screenshots used in this README
  paypal-sandbox-guide.md
  category-country-filter.md
```

## Run locally

1. Install the .NET SDK version selected by `global.json` and prepare a database supported by nopCommerce.
2. From the repository root, restore packages and start the web application:

   ```powershell
   dotnet restore src/Presentation/Nop.Web/Nop.Web.csproj
   dotnet run --project src/Presentation/Nop.Web/Nop.Web.csproj
   ```

3. Open the local URL shown by the application. On a new installation, complete the nopCommerce database and administrator setup.
4. Build and install the required custom plugins, select the Yumtrip theme, and configure the store's products, languages, currencies, and integrations.

Store content and admin settings live in the database. A fresh installation needs the catalogue and configuration in addition to the source code. Custom plugins must be built and installed before their features are available.

## Integration notes

- **Payments:** use PayPal Sandbox accounts for development. Sandbox transactions do not represent live payments. See the [PayPal Sandbox guide](project-docs/paypal-sandbox-guide.md).
- **Gift card email:** automatic delivery requires a working email provider, an active notification template, and the configured order-completion workflow. Local hosting alone does not prevent outgoing email.
- **Referral links:** a `localhost` link works only on the device opening it. Testing invitations on another device requires a reachable store URL.
- **Delivery:** shipping fees and shipment management do not automatically book a courier. Actual delivery arrangements or a carrier integration must be configured separately.
- **Credentials:** enter private integration credentials through the appropriate secure configuration or admin settings, and keep them out of screenshots and version control.

## Screenshots

The images above use files already stored in `project-docs/screenshots/`. Keep this folder with the README when publishing the repository. To show newer screenshots, replace those files or update the image paths.

## Credits and license

Yumtrip builds on [nopCommerce](https://www.nopcommerce.com/). See [LICENSE.md](LICENSE.md) for the platform's licensing terms. Third-party plugins and services retain their own terms.
