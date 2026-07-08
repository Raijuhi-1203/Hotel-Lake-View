<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="edit-food-item.aspx.cs" Inherits="admin_edit_food_item" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Edit Food Item</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Food Item<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtfood" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Rate<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtrate" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">CGST (%)<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtcgst" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">SGST (%)<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtsgst" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Qty<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtqty" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Taxble<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dbltaxble" class="form-control" runat="server">
                                    <asp:ListItem>YES</asp:ListItem>
                                    <asp:ListItem>NO</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit & Save</button>
                        <a class="btn btn-danger" href="manage-food-item.aspx">Back To List</a>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>