using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using StockManagement.Data.Configurations;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace StockManagement.Data
{
    public class StockManagementContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StockManagementContext" /> class.
        /// </summary>
        public StockManagementContext()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StockManagementContext" /> class.
        /// </summary>
        /// <param name="options">The options for this context.</param>
        public StockManagementContext(DbContextOptions<StockManagementContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the audit entries.
        /// </summary>
        public DbSet<AuditLog> AuditLogs { get; set; }

        /// <summary>
        /// Gets or sets the customers.
        /// </summary>
        public DbSet<Customer> Customers { get; set; }

        /// <summary>
        /// Gets or sets the materials.
        /// </summary>
        public DbSet<Material> Materials { get; set; }

        /// <summary>
        /// Gets or sets the orders.
        /// </summary>
        public DbSet<Order> Orders { get; set; }

        /// <summary>
        /// Gets or sets the order items.
        /// </summary>
        public DbSet<OrderItem> OrderItems { get; set; }

        /// <summary>
        /// Gets or sets the stock keeping units.
        /// </summary>
        public DbSet<StockKeepingUnit> StockKeepingUnits { get; set; }

        /// <summary>
        /// Gets or sets the stock keeping unit allocations.
        /// </summary>
        public DbSet<StockKeepingUnitAllocation> StockKeepingUnitAllocations { get; set; }

        /// <inheritdoc /> 
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            List<AuditEntry> auditEntries = LogChanges();
            int count = base.SaveChanges(acceptAllChangesOnSuccess);

            List<AuditLog> auditLogs = auditEntries
                .Select(auditEntry =>
                {
                    auditEntry.ResolveTemporaryProperties();
                    return auditEntry.ToAuditLog();
                })
                .ToList();
            AuditLogs.AddRange(auditLogs);
            base.SaveChanges(acceptAllChangesOnSuccess);

            return count;
        }

        /// <inheritdoc /> 
        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            List<AuditEntry> auditEntries = LogChanges();
            int count = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

            List<AuditLog> auditLogs = auditEntries
                .Select(auditEntry =>
                {
                    auditEntry.ResolveTemporaryProperties();
                    return auditEntry.ToAuditLog();
                })
                .ToList();
            await AuditLogs.AddRangeAsync(auditLogs, cancellationToken);
            await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

            return count;
        }

        /// <inheritdoc /> 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new MaterialConfiguration());
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
            modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
            modelBuilder.ApplyConfiguration(new StockKeepingUnitAllocationConfiguration());
            modelBuilder.ApplyConfiguration(new StockKeepingUnitConfiguration());
        }

        /// <summary>
        /// Create a log entry for each changed entity.
        /// </summary>
        /// <returns>Log entries.</returns>
        private List<AuditEntry> LogChanges()
        {
            // Force detection of changes.
            this.ChangeTracker.DetectChanges();

            List<AuditEntry> auditEntries = new List<AuditEntry>();
            foreach (EntityEntry entry in this.ChangeTracker.Entries())
            {
                // Skip entities that should not be audited
                if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                {
                    continue;
                }

                if (entry.Entity is AuditLog)
                {
                    continue;
                }

                // Create the audit entry.
                AuditEntry auditEntry = new AuditEntry(entry);

                // Add the properties
                foreach (PropertyEntry property in entry.Properties)
                {
                    if (property.Metadata.IsPrimaryKey())
                    {
                        auditEntry.AddKeyValue(property);
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.AddNewValue(property);
                            break;

                        case EntityState.Modified:
                            if (property.IsModified)
                            {
                                auditEntry.AddNewValue(property);
                                auditEntry.AddOldValue(property);
                            }
                            break;

                        case EntityState.Deleted:
                            auditEntry.AddOldValue(property);
                            break;
                    }
                }

                auditEntries.Add(auditEntry);
            }

            return auditEntries;
        }

        private class AuditEntry
        {
            /// <summary>
            /// JSON serializer options.
            /// </summary>
            private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
            {
                Converters =
                {
                    new JsonStringEnumConverter<AuditLogStatus>(),
                    new JsonStringEnumConverter<OrderStatus>(),
                    new JsonStringEnumConverter<Priority>(),
                    new JsonStringEnumConverter<StockKeepingUnitAllocationStatus>(),
                },
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true,
            };

            /// <summary>
            /// Initializes a new instance of the <see cref="AuditEntry" /> class.
            /// </summary>
            /// <param name="entry">The entity entry.</param>
            public AuditEntry(EntityEntry entry)
            {
                ChangeType = entry.State;
                EntityName = entry.Entity.GetType().Name;
                Entry = entry;
                Timestamp = DateTimeOffset.UtcNow;
            }

            /// <summary>
            /// Gets or sets the change type.
            /// </summary>
            public EntityState? ChangeType { get; }

            /// <summary>
            /// Gets the name of the entity.
            /// </summary>
            public string? EntityName { get; }

            /// <summary>
            /// Gets the entity entry.
            /// </summary>
            public EntityEntry Entry { get; }

            /// <summary>
            /// Gets the key values.
            /// </summary>
            public Dictionary<string, JsonNode?> KeyValues { get; } = new Dictionary<string, JsonNode?>();

            /// <summary>
            /// Gets the new values.
            /// </summary>
            public Dictionary<string, JsonNode?> NewValues { get; } = new Dictionary<string, JsonNode?>();

            /// <summary>
            /// Gets the old values.
            /// </summary>
            public Dictionary<string, JsonNode?> OldValues { get; } = new Dictionary<string, JsonNode?>();

            /// <summary>
            /// Gets the temporary properties.
            /// </summary>
            public List<PropertyEntry> TemporaryProperties { get; } = new List<PropertyEntry>();

            /// <summary>
            /// Gets or sets the timestamp.
            /// </summary>
            public DateTimeOffset Timestamp { get; set; }

            /// <summary>
            /// Add the specified property to the list of key values.
            /// </summary>
            /// <param name="property">The property to add.</param>
            public void AddKeyValue(IProperty property)
            {
                AddKeyValue(Entry.Property(property));
            }

            /// <summary>
            /// Add the specified property entry to the list of key values.
            /// </summary>
            /// <param name="property">The property entry to add.</param>
            public void AddKeyValue(PropertyEntry property)
            {
                if (property.IsTemporary)
                {
                    if (!TemporaryProperties.Contains(property))
                    {
                        TemporaryProperties.Add(property);
                    }

                    return;
                }

                string name = property.Metadata.Name;
                KeyValues.Add(name, Serialize(property, p => p.CurrentValue));
            }

            /// <summary>
            /// Add the specified property to the list of new values.
            /// </summary>
            /// <param name="property">The property to add.</param>
            public void AddNewValue(IProperty property)
            {
                AddNewValue(Entry.Property(property));
            }

            /// <summary>
            /// Add the specified property entry to the list of new vallues.
            /// </summary>
            /// <param name="property">The property entry to add.</param>
            public void AddNewValue(PropertyEntry property)
            {
                if (property.IsTemporary)
                {
                    if (!TemporaryProperties.Contains(property))
                    {
                        TemporaryProperties.Add(property);
                    }

                    return;
                }

                string name = property.Metadata.Name;
                NewValues.Add(name, Serialize(property, p => p.CurrentValue));
            }

            /// <summary>
            /// Add the specified property to the list of new values.
            /// </summary>
            /// <param name="property">The property to add.</param>
            public void AddOldValue(IProperty property)
            {
                AddOldValue(Entry.Property(property));
            }

            /// <summary>
            /// Add the specified property entry to the list of old values.
            /// </summary>
            /// <param name="property">The property entry to add.</param>
            public void AddOldValue(PropertyEntry property)
            {
                if (property.IsTemporary)
                {
                    throw new NotSupportedException();
                }

                string name = property.Metadata.Name;
                OldValues.Add(name, Serialize(property, p => p.OriginalValue));
            }

            /// <summary>
            /// Resolve temporary properties.
            /// </summary>
            public void ResolveTemporaryProperties()
            {
                foreach (PropertyEntry property in TemporaryProperties)
                {
                    string name = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        KeyValues.Add(name, Serialize(property, p => p.CurrentValue));
                    }

                    NewValues.Add(name, Serialize(property, p => p.CurrentValue));
                }

                TemporaryProperties.Clear();
            }

            /// <summary>
            /// Serialize the property.
            /// </summary>
            /// <param name="property">Property to serialize.</param>
            /// <param name="valueAccessor">A function to the value of the property.</param>
            /// <returns>The serialized property.</returns>
            private JsonNode? Serialize(PropertyEntry property, Func<PropertyEntry, object?> valueAccessor)
            {
                return JsonSerializer.SerializeToNode(valueAccessor(property), property.Metadata.ClrType, _options);
            }

            /// <summary>
            /// Returns the audit log instance.
            /// </summary>
            /// <returns>The audit log instance.</returns>
            public AuditLog ToAuditLog()
            {
                return new AuditLog
                {
                    ChangeType = ChangeType,
                    EntityId = ToJson(KeyValues),
                    EntityName = EntityName,
                    NewValues = ToJson(NewValues),
                    OldValues = ToJson(OldValues),
                    Status = AuditLogStatus.Created,
                    Timestamp = Timestamp,
                };
            }

            /// <summary>
            /// Returns the JSON representation of the specified dictionary.
            /// </summary>
            /// <param name="values">Values.</param>
            /// <returns>JSON representation.</returns>
            private string? ToJson(Dictionary<string, JsonNode?> values)
            {
                JsonObject obj = new JsonObject(values);
                return obj.ToJsonString(_options);
            }
        }
    }
}
