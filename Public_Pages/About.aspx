<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master" AutoEventWireup="true" CodeFile="About.aspx.cs" Inherits="Public_Pages_About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
   <asp:HyperLink runat="server"
  CssClass="btn btn-outline-primary btn-sm"
  NavigateUrl='<%# ResolveUrl("~/Public_Pages/ProductDetails.aspx?id=" + Eval("id")) %>' /> 
    <div class="row g-4 align-items-center">
  <div class="col-md-5">
    <asp:Image ID="imgAboutOwner" runat="server" CssClass="image-frame shadow-sm w-100"
      ImageUrl="~/Images/employee.jpg" AlternateText="Owner" />
  </div>
  <div class="col-md-7">
    <p>Meet Serena
Serena started this little sanctuary to share the joy of Malaysian craftsmanship—pieces made with care, color, and character. From batik textiles to hand-painted ceramics, she curates each item so it feels personal and memorable.

We’re a small, friendly boutique in Kuala Lumpur, specialising in artisanal gifts that tell a story. We work closely with local makers and small studios, prioritising quality materials and fair practices.

What you’ll find:
Thoughtful souvenirs, everyday accessories, home décor, and limited-run pieces you won’t see everywhere else. Whether you’re shopping for a celebration, a thank-you, or a little self-treat, we’ve got something that feels just right.
We check each item before it reaches the shelf, wrap it with care, and offer fast delivery across Malaysia.</p>
    <p class="mb-0">Our store is warm, friendly, and always happy to recommend thoughtful presents.</p>
  </div>
</div>
</asp:Content>

