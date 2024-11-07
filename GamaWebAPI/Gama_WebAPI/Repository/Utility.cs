using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class Utility
    {
        public static List<ChangeViewModel> GetChanges<T>(T oldEntity, T newEntity, string changeContext,
                                                string user, List<String> ExcludedProperties)
        {
            Type type = oldEntity.GetType();
            List<ChangeViewModel> changes = new List<ChangeViewModel>();

            //check each property for change
            foreach (var property in type.GetProperties())
            {
                //avoid comparing ids for associated ids, depend on properties
                if (property.Name.Contains("ID"))
                    continue;

                //check excluded properties
                if (ExcludedProperties != null && ExcludedProperties.Contains(property.Name))
                    continue;

                var oldPropertyValue = property.GetValue(oldEntity, null);
                var newPropertyValue = property.GetValue(newEntity, null);

                //do not track adding new values, only modification and deletion of values
                if (oldPropertyValue == null || String.IsNullOrEmpty(oldPropertyValue.ToString().Trim()))
                    continue;

                //Convention - for combobox based fields, corresponding field might be present as Text
                //change in text will always be there, but in combobox it may or may not be there, so give
                //preference to Text, but remove "Text" part to make it more meaningful

                bool hasText = false;

                foreach (var prop in type.GetProperties())
                {
                    if (String.Concat(property.Name.ToLower(), "text").Equals(prop.Name.ToLower()) ||
                        String.Concat(property.Name.ToLower(), "string").Equals(prop.Name.ToLower()))
                    {
                        hasText = true;
                        break;
                    }
                }

                if (hasText)
                    continue;

                if (!((newPropertyValue ?? new object()).Equals(oldPropertyValue)))
                {
                    changes.Add(new ChangeViewModel()
                    {
                        What = property.Name.Replace("Text", "").Replace("String", ""),
                        Where = changeContext,
                        FromValue = (oldPropertyValue ?? "").ToString(),
                        ToValue = (newPropertyValue ?? "").ToString(),
                        Why = " ", //this will be given by the user
                        When = DateTime.Now,
                        ByWhom = user
                    });
                }
            }

            return changes;
        }

        public static List<ChangeViewModel> GetChangeLog(RadiographyContext db, string changeContext, string user, string why)
        {
            List<ChangeViewModel> changeLog = new List<ChangeViewModel>();
            var changedEntities = db.ChangeTracker.Entries().Where(e => e.State != Microsoft.EntityFrameworkCore.EntityState.Detached || e.State != Microsoft.EntityFrameworkCore.EntityState.Unchanged).ToList();
            changedEntities.ForEach(change =>
            {
                foreach (var prop in change.OriginalValues.Properties)
                {
                    var originalValue = change.OriginalValues[prop].ToString();
                    var updatedValue = change.CurrentValues[prop].ToString();
                    if (originalValue != updatedValue)
                    {
                        string changeContextString = String.Concat(changeContext, "-",
                                                                       (updatedValue ?? "").ToString());

                        var changes = new ChangeViewModel
                        {
                            What = prop.Name.Replace("Text", "").Replace("String", ""),
                            Where = changeContextString,
                            FromValue = (originalValue ?? "").ToString(),
                            ToValue = (updatedValue ?? "").ToString(),
                            Why = why, //this will be given by the user
                            When = DateTime.Now,
                            ByWhom = user
                        };
                        changeLog.Add(changes);
                    }
                }
            });


            //foreach (var entry in db.ChangeTracker.Entries())
            //{
            //    if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Detached || entry.State == Microsoft.EntityFrameworkCore.EntityState.Unchanged)
            //        continue;

            //    foreach (var property in entry.Properties)
            //    {
            //        string propertyName = property.Metadata.Name;

            //        if (property.Metadata.IsPrimaryKey())
            //        {
            //            auditEntry.KeyValues[propertyName] = property.CurrentValue;
            //            continue;
            //        }
            //        switch (entry.State)
            //        {
            //            case EntityState.Added:
            //                string changeContextString = String.Concat(changeContext, "-",
            //                                                           ("" ?? "").ToString());
            //                var changes = new ChangeViewModel
            //                {
            //                    What = prop.Name.Replace("Text", "").Replace("String", ""),
            //                    Where = changeContextString,
            //                    FromValue = "",
            //                    ToValue = property.CurrentValue,
            //                    Why = why, //this will be given by the user
            //                    When = DateTime.Now,
            //                    ByWhom = user
            //                };
            //                changeLog.Add(changes);
            //                break;
            //            case EntityState.Deleted:
            //                string changeContextString = String.Concat(changeContext, "-",
            //                                                           ("" ?? "").ToString());
            //                var changes = new ChangeViewModel
            //                {
            //                    What = prop.Name.Replace("Text", "").Replace("String", ""),
            //                    Where = changeContextString,
            //                    FromValue = property.OriginalValue,
            //                    ToValue = "",
            //                    Why = why, //this will be given by the user
            //                    When = DateTime.Now,
            //                    ByWhom = user
            //                };
            //                changeLog.Add(changes);
            //                break;
            //            case EntityState.Modified:
            //                if (property.IsModified)
            //                {
            //                    string changeContextString = String.Concat(changeContext, "-",
            //                                                           (property.CurrentValue ?? "").ToString());
            //                    var changes = new ChangeViewModel
            //                    {
            //                        What = propertyName.Replace("Text", "").Replace("String", ""),
            //                        Where = changeContextString,
            //                        FromValue = (property.OriginalValue ?? "").ToString(),
            //                        ToValue = (property.CurrentValue ?? "").ToString(),
            //                        Why = why, //this will be given by the user
            //                        When = DateTime.Now,
            //                        ByWhom = user
            //                    };
            //                    changeLog.Add(changes);
            //                }
            //                break;
            //        }
            //    }
            //}

            return changeLog;
        }
    }
}
