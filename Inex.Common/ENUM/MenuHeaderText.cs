using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Common.ENUM
{
    public enum MenuHeaderText
    {
        [Description("Item Company")]
        ItemCompany = 1,
        [Description("Item Category")]
        ItemCategory,
        [Description("Item Master")]
        ItemMaster,
        [Description("Item SubCategory")]
        ItemSubCategory,
        [Description("Supplier")]
        Supplier,
        [Description("Generic Name")]
        GenericName,
        [Description("HSN Code")]
        HSNCode,
        [Description("Purchase Order")]
        PurchaseOrder,
        [Description("Counter Sale")]
        CounterSale,
        [Description("GRN")]
        GRN,
        [Description("GRN List")]
        GRNList,
        [Description("Store Page")]
        StorePage,
        [Description("Purchase Order Search")]
        POSearch,
        [Description("Sale Search")]
        SaleSearch,
        [Description("GRN Return")]
        GRNReturn,
        [Description("Damage Item")]
        DamageItem,
        [Description("Issue To Department")]
        IssueToDepartment,
        [Description("Issue To Department List")]
        IsssueToDepartmentList,
        [Description("Counter Sale Return")]
        CounterSaleReturn,
        [Description("Expiry Item")]
        ExpiryItem,
        [Description("Non Movable Item")]
        NonMovableItem,
        [Description("Item Stock")]
        ItemStock,
        [Description("Indent Item Header")]
        IndentItemMaster,
        [Description("Indent Item Lookup")]
        IndentItemHeaderLookup,
        [Description("Min Stock Items")]
        MinStock

    }

    public static class EnumDescription
    {
        public static string GetEnumDescription(this Enum value)
        {
            // variables  
            var enumType = value.GetType();
            var field = enumType.GetField(value.ToString());
            var attributes = field.GetCustomAttributes(typeof(DescriptionAttribute), false);

            // return  
            return attributes.Length == 0 ? value.ToString() : ((DescriptionAttribute)attributes[0]).Description;
        }

    }
}
