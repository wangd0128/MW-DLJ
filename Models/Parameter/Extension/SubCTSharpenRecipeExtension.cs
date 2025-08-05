using MwFramework.ManagerService;
using MXSDC2023.Models.Parameter.Recipe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.Extension
{
    internal static class RecipeInfoItemExtension
    {

        internal static T GetSubCTValue<T>(this RecipeInfoItem recipe, string propertyName)
        {
            var getproperty = propertyName;
            if (recipe.SetModel == EnumType.ParameterSetModel.FollowZ1)
            {
                getproperty = getproperty.Replace("Z2", "Z1");
            }
            else if (recipe.SetModel == EnumType.ParameterSetModel.FollowZ2)
            {
                getproperty = getproperty.Replace("Z1", "Z2");
            }
            var prop = recipe.GetType().GetProperty(getproperty);
            return (T)prop.GetValue(recipe);
        }


    }
}
