<%@ Page Title="Manage Products" Language="C#" MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="Products.aspx.cs" Inherits="Admin_Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container py-4">
    <h2 class="section-title">Manage Products</h2>

    <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" CssClass="table table-striped"
        DataKeyNames="id"
        OnRowEditing="gvProducts_RowEditing"
        OnRowCancelingEdit="gvProducts_RowCancelingEdit"
        OnRowUpdating="gvProducts_RowUpdating"
        OnRowDeleting="gvProducts_RowDeleting">

      <Columns>
        <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="True" />

        <%-- Image preview + upload when editing --%>
        <asp:TemplateField HeaderText="Image">
          <ItemTemplate>
            <asp:Image ID="imgThumb" runat="server" Width="70"
              ImageUrl='<%# ResolveUrl("~/Image.ashx?id=" + Eval("id")) %>' />
          </ItemTemplate>
          <EditItemTemplate>
            <asp:FileUpload ID="fuEditImage" runat="server" />
            <small class="text-muted d-block">Leave empty to keep current image.</small>
            <div class="mt-1">
              <asp:Image ID="imgThumbEdit" runat="server" Width="70"
                ImageUrl='<%# ResolveUrl("~/Image.ashx?id=" + Eval("id")) %>' />
            </div>
          </EditItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="name" HeaderText="Name" />
        <asp:BoundField DataField="price" HeaderText="Price" DataFormatString="{0:F2}" HtmlEncode="false" />
        <asp:BoundField DataField="quantity" HeaderText="Qty" />
        <asp:CheckBoxField DataField="is_show" HeaderText="Visible" />
        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
      </Columns>
    </asp:GridView>

    <h5 class="mt-4">Add New Product</h5>
    <div class="row g-2">
      <div class="col"><asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Name" /></div>
      <div class="col"><asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" placeholder="Price" /></div>
      <div class="col"><asp:TextBox ID="txtQty" runat="server" CssClass="form-control" placeholder="Qty" /></div>
      <div class="col">
        <asp:FileUpload ID="fuAddImage" runat="server" CssClass="form-control" />
        <small class="text-muted">JPG/PNG/GIF/WebP • max 2MB</small>
      </div>
      <div class="col-auto">
        <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" Text="Add" OnClick="btnAdd_Click" />
      </div>
    </div>

    <asp:Label ID="lblAdmin" runat="server" CssClass="ms-2 text-danger"></asp:Label>
  </div>
</asp:Content>
