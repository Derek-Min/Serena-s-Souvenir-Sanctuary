<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Public_Pages_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <section class="hero-banner hero-has-image" style="left: 0px; top: 16px">
  <div class="hero-visual"></div>
  <div class="hero-overlay"></div>
  <div class="container hero-content py-5">
    <div class="row">
      <div class="col-lg-7">
        <h1 class="display-5 fw-bold">Handcrafted Souvenirs</h1>
        <p class="lead">Colourful gifts inspired by Malaysia curated by Serena and crafted by local artisans.</p>
        <a runat="server" href="/Public_Pages/Products.aspx" class="btn btn-lg btn-light shadow-sm">Shop Now</a>
      </div>
    </div>
  </div>
</section>

<section class="feature-gallery">
  <div class="container py-5">
    <div class="row g-4 align-items-center">
      <div class="col-lg-7">
        <asp:Image ID="imgStore" runat="server" CssClass="image-frame shadow-lg w-100"
          ImageUrl="/Images/Souvenir-store.jpg" AlternateText="Souvenir store interior" />
      </div>
      <div class="col-lg-5">
        <div class="profile-card card border-0 shadow-sm p-4">
          <div class="d-flex align-items-center">
            <asp:Image ID="imgOwner" runat="server" CssClass="profile-photo rounded-circle me-3"
              ImageUrl="~/Images/employee.jpg" AlternateText="Store owner" />
            <div>
              <h5 class="mb-1">Meet Serena</h5>
              <p class="text-muted mb-0">Our friendly owner who curates every item you see in the shop.</p>
            </div>
          </div>
          <p class="mt-3 mb-0">From batik keychains to hand-painted ceramics, each piece tells a story. Visit our shop or order online fast delivery nationwide.</p>
        </div>
      </div>
    </div>
  </div>
</section>
</asp:Content>

