using BigCommerceNET.Misc;
using BigCommerceNET.Models.Command;
using BigCommerceNET.Models.Category;
using BigCommerceNET.Models.Configuration;
using BigCommerceNET.Services;
using Netco.ActionPolicyServices;

namespace BigCommerceNET
{
    /// <summary>
    /// The big commerce categories service v3.
    /// </summary>
    sealed class BigCommerceCategoriesServiceV3 : BigCommerceBaseCategoriesService, IBigCommerceCategoriesService
	{

        /// <summary>
        /// Initializes a new instance of the <see cref="BigCommerceCategoriesServiceV3"/> class.
        /// </summary>
        /// <param name="services">The services.</param>
        public BigCommerceCategoriesServiceV3( WebRequestServices services ) : base( services )
		{
		}

        #region Get		

        /// <summary>
        /// Gets the categories.
        /// </summary>
        /// <returns><![CDATA[A List<BigCommerceCategory>.]]></returns>
        public List<BigCommerceCategory> GetCategories()
        {
            var categories = new List<BigCommerceCategory>();
            var marker = this.GetMarker();

            for (var i = 1; i < int.MaxValue; i++)
            {
                var endpoint = ParamsBuilder.CreateGetNextPageParams(new BigCommerceCommandConfig(i, this.RequestMaxLimit));
                var categoriesWithinPage = ActionPolicy.From(ActionPolicies.CanRetry).Retry(ActionPolicies.RetryCount, (ex, retryAttempt) =>
                {
                    if (PageAdjuster.TryAdjustPageIfResponseTooLarge(new PageInfo(i, this.RequestMaxLimit), this.RequestMinLimit, ex, out var newPageInfo))
                    {
                        i = newPageInfo.Index;
                        this.RequestMaxLimit = newPageInfo.Size;
                    }

                    ActionPolicies.LogRetryAndWait(ex, marker, endpoint, retryAttempt);
                }).Get(() => {
                    return Complete(this._webRequestServices!.GetResponseByRelativeUrl<BigCommerceCategoryInfoData>(BigCommerceCommand.GetCategoriesV3, endpoint, marker), x => x.Data != null, BigCommerceCommand.GetCategoriesV3);
                });

                this.CreateApiDelay(categoriesWithinPage!.Limits).Wait(); //API requirement

                foreach (var category in categoriesWithinPage.Response.Data)
                {
                    var CatURL = category.Category_URL;

                    categories.Add(new BigCommerceCategory
                    {
                        Id = category.Id,
                        Category_URL = new BigCommerceCategoryURL()
                        {
                            Url = CatURL!.Url
                        },
                        Category_Name = category.Name!,
                        IsVisible = category.IsVisible,
						Parent_Id = category.Parent_Id,
						SortOrder = category.SortOrder
                    });
                }

                if (categoriesWithinPage.Response.Data.Length < RequestMaxLimit)
                    break;
            }


            return categories;
        }

        /// <summary>
        /// Gets the categories asynchronously.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns><![CDATA[A Task<List<BigCommerceCategory>>.]]></returns>
        public async Task<List<BigCommerceCategory>> GetCategoriesAsync(CancellationToken token)
		{			
			var categories = new List<BigCommerceCategory>();
			var marker = this.GetMarker();

			for (var i = 1; i < int.MaxValue; i++)
			{
				var endpoint = ParamsBuilder.CreateGetNextPageParams(new BigCommerceCommandConfig(i, this.RequestMaxLimit));
				var categoriesWithinPage = await ActionPolicyAsync.From(ActionPolicies.CanRetry).RetryAsync(ActionPolicies.RetryCount, (ex, retryAttempt) =>
				{
					if (PageAdjuster.TryAdjustPageIfResponseTooLarge(new PageInfo(i, this.RequestMaxLimit), this.RequestMinLimit, ex, out var newPageInfo))
					{
						i = newPageInfo.Index;
						this.RequestMaxLimit = newPageInfo.Size;
					}

					return ActionPolicies.LogRetryAndWaitAsync(ex, marker, endpoint, retryAttempt);
				}).Get(async () => {
					return Complete(await this._webRequestServices!.GetResponseByRelativeUrlAsync<BigCommerceCategoryInfoData>(BigCommerceCommand.GetCategoriesV3, endpoint, marker), x => x.Data != null, BigCommerceCommand.GetCategoriesV3);
				});

				await this.CreateApiDelay(categoriesWithinPage.Limits, token ); //API requirement

				foreach (var category in categoriesWithinPage.Response.Data)
				{
					var productCatURL = category.Category_URL;

					categories.Add(new BigCommerceCategory
					{
						Id = category.Id,
						Category_URL = new BigCommerceCategoryURL()
						{
							Url = productCatURL!.Url
						},
						Category_Name = category.Name!,
                        IsVisible = category.IsVisible,
                        Parent_Id = category.Parent_Id,
                        SortOrder = category.SortOrder
                    });
				}

				if (categoriesWithinPage.Response.Data.Length < RequestMaxLimit)
					break;
			}

			return categories;
		}
		
		#endregion

		#region Update		

		#endregion

		#region Misc
		
		#endregion
	}
}