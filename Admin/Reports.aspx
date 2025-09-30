<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Reports.aspx.cs" Inherits="Admin_Reports" MasterPageFile="~/MaterPages/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 <div class="container my-4">

  <h2 class="mb-3">Reports</h2>

  <!-- Top buttons -->
  <div class="btn-group mb-4" role="group" aria-label="Report switch">
    <asp:LinkButton ID="btnShowOrders"    runat="server" CssClass="btn btn-primary"
        OnClick="btnShowOrders_Click"    Text="Orders Report" />
    <asp:LinkButton ID="btnShowProducts"  runat="server" CssClass="btn btn-outline-primary"
        OnClick="btnShowProducts_Click"  Text="Products Report" />
   <!-- <asp:LinkButton ID="btnShowCustomers" runat="server" CssClass="btn btn-outline-primary"
        OnClick="btnShowCustomers_Click" Text="Customers" />
    <asp:LinkButton ID="btnShowAddresses" runat="server" CssClass="btn btn-outline-primary"
        OnClick="btnShowAddresses_Click" Text="Addresses" /> -->
  </div>

  <!-- Shared filters (dates apply to Orders/Products; Customers/Addresses ignore them) -->
  <asp:Panel runat="server" CssClass="card p-3 mb-4">
  <div class="row g-3">
    <div class="col-md-3">
      <label class="form-label">From Date</label>
      <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control"
                   TextMode="Date" AutoPostBack="true" OnTextChanged="FilterChanged" />
    </div>
    <div class="col-md-3">
      <label class="form-label">To Date</label>
      <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control"
                   TextMode="Date" AutoPostBack="true" OnTextChanged="FilterChanged" />
    </div>
    <div class="col-md-3">
      <label class="form-label">Order Status</label>
      <asp:DropDownList ID="ddlOrderStatus" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
        <asp:ListItem Text="(All)" Value="" />
        <asp:ListItem Text="Pending"   Value="Pending" />
        <asp:ListItem Text="Paid"      Value="Paid" />
        <asp:ListItem Text="Shipped"   Value="Shipped" />
        <asp:ListItem Text="Completed" Value="Completed" />
        <asp:ListItem Text="Cancelled" Value="Cancelled" />
      </asp:DropDownList>
    </div>
    <div class="col-md-3 d-flex align-items-end gap-2">
      <asp:Button ID="btnApply" runat="server" CssClass="btn btn-primary"
                  Text="Apply Filters" OnClick="FilterChanged" />
      <asp:Button ID="btnClear" runat="server" CssClass="btn btn-outline-secondary"
                  Text="Clear" OnClick="btnClear_Click" />
    </div>
  </div>
</asp:Panel>


  <!-- Switchable content -->
  <asp:MultiView ID="mvReports" runat="server" ActiveViewIndex="0">
    <!-- 0: Orders -->
    <asp:View ID="vwOrders" runat="server">
      <div class="d-flex gap-2 mb-3">
        <asp:Button ID="btnPreviewOrders"  runat="server" CssClass="btn btn-secondary"
            Text="Preview Orders" OnClick="btnPreviewOrders_Click" />
        <asp:Button ID="btnDownloadOrders" runat="server" CssClass="btn btn-success"
            Text="Download Orders (CSV)" OnClick="btnDownloadOrders_Click" />
      </div>
      <asp:GridView ID="gvOrders" runat="server" CssClass="table table-striped table-bordered"
          AutoGenerateColumns="true" Visible="false" />
    </asp:View>

    <!-- 1: Products -->
    <asp:View ID="vwProducts" runat="server">
      <div class="d-flex gap-2 mb-3">
        <asp:Button ID="btnPreviewProducts"  runat="server" CssClass="btn btn-secondary"
            Text="Preview Products" OnClick="btnPreviewProducts_Click" />
        <asp:Button ID="btnDownloadProducts" runat="server" CssClass="btn btn-success"
            Text="Download Products (CSV)" OnClick="btnDownloadProducts_Click" />
      </div>
      <asp:GridView ID="gvProducts" runat="server" CssClass="table table-striped table-bordered"
          AutoGenerateColumns="true" Visible="false" />
    </asp:View>

    <!-- 2: Customers -->
    <asp:View ID="vwCustomers" runat="server">
      <div class="d-flex gap-2 mb-3">
        <asp:Button ID="btnPreviewCustomers"  runat="server" CssClass="btn btn-secondary"
            Text="Preview Customers" OnClick="btnPreviewCustomers_Click" />
        <asp:Button ID="btnDownloadCustomers" runat="server" CssClass="btn btn-success"
            Text="Download Customers (CSV)" OnClick="btnDownloadCustomers_Click" />
      </div>
      <asp:GridView ID="gvCustomers" runat="server" CssClass="table table-striped table-bordered"
          AutoGenerateColumns="true" Visible="false" />
    </asp:View>

    <!-- 3: Addresses -->
    <asp:View ID="vwAddresses" runat="server">
      <div class="d-flex gap-2 mb-3">
        <asp:Button ID="btnPreviewAddresses"  runat="server" CssClass="btn btn-secondary"
            Text="Preview Addresses" OnClick="btnPreviewAddresses_Click" />
        <asp:Button ID="btnDownloadAddresses" runat="server" CssClass="btn btn-success"
            Text="Download Addresses (CSV)" OnClick="btnDownloadAddresses_Click" />
      </div>
      <asp:GridView ID="gvAddresses" runat="server" CssClass="table table-striped table-bordered"
          AutoGenerateColumns="true" Visible="false" />
    </asp:View>
  </asp:MultiView>

  <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mt-3" Visible="false" />
</div>

</asp:Content>
