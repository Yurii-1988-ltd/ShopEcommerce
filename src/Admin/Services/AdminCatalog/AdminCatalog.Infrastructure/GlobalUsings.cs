
global using AdminCatalog.Domain.Entities.Products;
global using AdminCatalog.Domain.ValueObjects;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using AdminCatalog.Domain.Interfaces;
global using AdminCatalog.Infrastructure.Events;
global using AdminCatalog.Infrastructure.Persistence;
global using Infrastructure.Messages.Interfaces;
global using MassTransit;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;