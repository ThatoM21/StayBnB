using Microsoft.AspNetCore.Identity;
using StayBnB.Models;
using StayBnB.Data;
using Microsoft.EntityFrameworkCore;

namespace StayBnB.Data;

public static class RoleSeeder
{
    public static async Task SeedRolesAndSuperAdmin(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        string[] roles = { "Guest", "Host", "Admin", "SuperAdmin" };
        foreach (string role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 1. Seed SuperAdmin Account
        string email = "superadmin@staybnb.local";
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Staybnb",
                LastName = "SuperAdmin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, "Staybnb123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, "SuperAdmin");
        }
        else if (!await userManager.IsInRoleAsync(user, "SuperAdmin"))
        {
            await userManager.AddToRoleAsync(user, "SuperAdmin");
        }

        // 2. Seed Sample Properties if database is empty
        if (await context.HostProperties.CountAsync() < 45)
        {
            var hostUser = user; // Associate sample properties with superadmin/host for demo

            var properties = new List<HostProperty>
            {

                new HostProperty { Title = "Soweto Township Heritage Suite", Description = "Cultural and modern experience in the heart of Soweto.", PricePerNight = 950m, Address = "Johannesburg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Karoo Desert Star Gazing Retreat", Description = "Secluded cottage under vast starry skies.", PricePerNight = 1600m, Address = "Prince Albert, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Blyde River Canyon Chalet", Description = "Overlooking breathtaking natural wonders.", PricePerNight = 2500m, Address = "Graskop, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "St. Lucia Estuary Lodge", Description = "Close to hippos, wetlands, and pristine beaches.", PricePerNight = 1850m, Address = "St. Lucia, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600566753376-12c8ab7fb75b?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Wild Coast Ocean View Cabin", Description = "Rugged coastline and pristine untouched nature.", PricePerNight = 1400m, Address = "Port St. Johns, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Golden Gate Highland Retreat", Description = "Sandstone cliffs and majestic mountain air.", PricePerNight = 2100m, Address = "Clarens, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1583847268964-b28dc8f51f92?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Swellendam Historic Farmhouse", Description = "Charming heritage stay in a scenic valley.", PricePerNight = 1900m, Address = "Swellendam, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1513694203232-719a280e022f?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Hogsback Mystic Forest Cottage", Description = "Magical mountain hideaway in an ancient forest.", PricePerNight = 1250m, Address = "Hogsback, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1613490493576-7fde63acd811?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Lamberts Bay Beach House", Description = "Relaxing West Coast fishing village retreat.", PricePerNight = 1650m, Address = "Lamberts Bay, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Midrand Corporate Executive Suite", Description = "Conveniently located between Johannesburg and Pretoria.", PricePerNight = 1500m, Address = "Midrand, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1502005229762-cf1b4da7c5d6?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Fourways Luxury Townhouse", Description = "Modern styling close to major entertainment hubs.", PricePerNight = 2200m, Address = "Johannesburg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1571003123894-1f0594d2b5d9?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Menlyn Modern Apartment", Description = "Sophisticated urban living next to premier shopping.", PricePerNight = 1700m, Address = "Pretoria, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1568605117036-5fe5e7bab0b7?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Ballito Beachfront Sanctuary", Description = "Wake up to direct ocean horizons.", PricePerNight = 3100m, Address = "Ballito, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Constantia Valley Wine Estate", Description = "Luxury nestled among historic vineyards.", PricePerNight = 5500m, Address = "Cape Town, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1512915922686-57c11dde9b6b?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Stellenbosch Mountain Escape", Description = "Spectacular views of the university town and peaks.", PricePerNight = 3400m, Address = "Stellenbosch, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1470770841072-f978cf4d019e?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Hermanus Whale Coast Villa", Description = "Prime whale watching from your private balcony.", PricePerNight = 4200m, Address = "Hermanus, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1534567153574-2b12153a87f0?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Knysna Lagoon Waterfront Haven", Description = "Private mooring and calm waters.", PricePerNight = 3800m, Address = "Knysna, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Drakensberg Peak Sanctuary", Description = "Rugged highlands and hiking trails at your doorstep.", PricePerNight = 2600m, Address = "Drakensberg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Umhlanga Rocks Coastal Retreat", Description = "Steps away from the iconic lighthouse and promenade.", PricePerNight = 3500m, Address = "Umhlanga, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600565193348-f74bd3c7ccdf?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Magaliesburg Countryside Lodge", Description = "Peaceful weekend escape surrounded by nature.", PricePerNight = 1750m, Address = "Magaliesburg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://za.pinterest.com/pin/838373286924336647/" } } },
                new HostProperty { Title = "Luxury Apartment", Description = "Modern luxury apartment overlooking the city skyline with high-end finishes.", PricePerNight = 1320m, Address = "Durban, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Exceptional Villa in Nature", Description = "Stunning villa surrounded by lush greenery and private pool.", PricePerNight = 1320m, Address = "Drakensberg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Cozy 3 Bedroom House", Description = "Spacious family home in a quiet neighborhood with full amenities.", PricePerNight = 8325m, Address = "Nelspruit, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Cozy Holiday Cabin", Description = "Escape to our cozy forest cabin tucked away among towering trees.", PricePerNight = 1230m, Address = "Mpumalanga, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1448375240586-882707db888b?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Secluded Coastal Cottage", Description = "Relax to the sound of crashing waves in this peaceful coastal getaway.", PricePerNight = 1950m, Address = "Hermanus, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1510798831971-661eb04b3739?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Modern Sandton Penthouse", Description = "Breathtaking views right in the heart of the financial district.", PricePerNight = 4500m, Address = "Johannesburg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Beautiful Beachfront Villa", Description = "Step right out onto the golden sands from this gorgeous beachfront stay.", PricePerNight = 2100m, Address = "Umhlanga, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1507089947368-19c1da9775ae?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Cozy Cottage", Description = "Relax to the sound of crashing waves.", PricePerNight = 1950m, Address = "Cape Town, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://unsplash.com/photos/modern-living-room-with-fireplace-and-forest-view-fZHP8uq6WhQ" } } },
                new HostProperty { Title = "Modern Sandton Penthouse", Description = "Breathtaking views in the financial district.", PricePerNight = 4500m, Address = "Johannesburg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Vineyard Estate Manor", Description = "Tranquil wine farm experience with mountain views.", PricePerNight = 3100m, Address = "Stellenbosch, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Clifton Designer Beach Bungalow", Description = "Direct beach access and sunset views.", PricePerNight = 5800m, Address = "Cape Town, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Knysna Lagoon View Lodge", Description = "Overlooking the stunning Knysna Heads.", PricePerNight = 1800m, Address = "Knysna, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Historic Pretoria Heritage Home", Description = "Charming jacaranda-lined suburb retreat.", PricePerNight = 1450m, Address = "Pretoria, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Bushveld Safari Lodge", Description = "Spot wildlife right from your deck.", PricePerNight = 3400m, Address = "Hoedspruit, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1600566753376-12c8ab7fb75b?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Umhlanga Ridge Chic Loft", Description = "Walking distance to shops and restaurants.", PricePerNight = 1150m, Address = "Umhlanga, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Ballito Family Beach House", Description = "Spacious entertainment areas near the ocean.", PricePerNight = 2800m, Address = "Ballito, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1583847268964-b28dc8f51f92?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Franschhoek Valley Cottage", Description = "Cozy retreat near world-class culinary spots.", PricePerNight = 2200m, Address = "Franschhoek, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1513694203232-719a280e022f?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Plettenberg Bay Ocean View Villa", Description = "Panoramic views of the Indian Ocean.", PricePerNight = 4100m, Address = "Plettenberg Bay, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1613490493576-7fde63acd811?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Magaliesberg Mountain Chalet", Description = "Peaceful escape into the rugged mountains.", PricePerNight = 1600m, Address = "Magaliesburg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Rosebank Urban Apartment", Description = "Vibrant city living with modern aesthetics.", PricePerNight = 1350m, Address = "Johannesburg, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1502005229762-cf1b4da7c5d6?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Camps Bay Sunset Sanctuary", Description = "Overlooking the Twelve Apostles peaks.", PricePerNight = 6200m, Address = "Cape Town, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1571003123894-1f0594d2b5d9?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Muldersdrift Country Estate", Description = "Lush gardens and peaceful surroundings.", PricePerNight = 1900m, Address = "Muldersdrift, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://unsplash.com/photos/white-sofa-chair-near-fireplace-H-1j_s0dhCw" } } },
                new HostProperty { Title = "Sun City Resort Villa", Description = "Right next to world-class entertainment and golf.", PricePerNight = 3900m, Address = "Rustenburg, South Africa", HostId = hostUser.Id,PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Bloubergstrand Kite Surfer's Den", Description = "Unmatched views of Table Mountain across the bay.", PricePerNight = 1750m, Address = "Cape Town, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1512915922686-57c11dde9b6b?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Drakensberg Escarpment Lodge", Description = "Majestic mountain views and crisp air.", PricePerNight = 2400m, Address = "Winterton, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1470770841072-f978cf4d019e?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Umhlanga Rocks Penthouse", Description = "Ultra-modern beachfront living at its finest.", PricePerNight = 5100m, Address = "Umhlanga, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1534567153574-2b12153a87f0?auto=format&fit=crop&w=600&q=80" } } },
                new HostProperty { Title = "Hartbeespoort Dam Waterfront Home", Description = "Private boat dock and stunning water views.", PricePerNight = 3200m, Address = "Hartbeespoort, South Africa", HostId = hostUser.Id, PropertyImages = new List<PropertyImage> { new PropertyImage { ImageUrl = "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?auto=format&fit=crop&w=600&q=80" } } }
            };


            context.HostProperties.AddRange(properties);
            await context.SaveChangesAsync();
        }
    }
}