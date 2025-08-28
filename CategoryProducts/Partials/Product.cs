using CategoryProducts.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace CategoryProducts.Models
{
	//做一個Metadata來描述
	[ModelMetadataType(typeof(ProductMetadata))]
	public partial class Product
	{
	}
}
