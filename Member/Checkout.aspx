<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="Checkout.aspx.cs" Inherits="Member_Checkout" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

  <div class="container py-4">
    <h2 class="section-title">Checkout</h2>

    <!-- Show validation errors -->
    <asp:ValidationSummary ID="vs1" runat="server" CssClass="text-danger mb-3"
                           ValidationGroup="co" />

    <div class="row g-4">
      <div class="col-lg-6">

        <div class="mb-3">
          <label for="txtAddress" class="form-label">Address</label>
          <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" />
          <asp:RequiredFieldValidator ID="rfvAddr" runat="server"
              ControlToValidate="txtAddress" ErrorMessage="Address is required."
              CssClass="text-danger" Display="Dynamic" ValidationGroup="co" />
        </div>

        <div class="mb-3">
          <label for="txtPostal" class="form-label">Postal Code</label>
          <asp:TextBox ID="txtPostal" runat="server" CssClass="form-control" />
          <asp:RequiredFieldValidator ID="rfvPostal" runat="server"
              ControlToValidate="txtPostal" ErrorMessage="Postal code is required."
              CssClass="text-danger" Display="Dynamic" ValidationGroup="co" />
        </div>

        <div class="mb-3">
          <label for="txtCity" class="form-label">City</label>
          <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" />
          <asp:RequiredFieldValidator ID="rfvCity" runat="server"
              ControlToValidate="txtCity" ErrorMessage="City is required."
              CssClass="text-danger" Display="Dynamic" ValidationGroup="co" />
        </div>

        <div class="mb-3">
          <label class="form-label">Payment Type</label>
          <asp:RadioButtonList ID="rbPaymentType" runat="server" CssClass="form-check"
                               RepeatDirection="Horizontal">
            <asp:ListItem Text="Cash on Delivery" Value="COD" Selected="True" />
            <asp:ListItem Text="Online Transfer" Value="BankTransfer" />
            <asp:ListItem Text="Card" Value="Card" />
          </asp:RadioButtonList>
        </div>

        <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order"
                    CssClass="btn btn-success"
                    ValidationGroup="co"
                    UseSubmitBehavior="false"
                    OnClick="btnPlaceOrder_Click" />
        

        <asp:Label ID="lblOrderStatus" runat="server" CssClass="ms-3"></asp:Label>

      </div>
    </div>
  </div>

</asp:Content>
