<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="edit-policy.aspx.cs" Inherits="admin_edit_policy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Edit Policy</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Checkout Time<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtctime" TextMode="Time" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Grace Hour<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtghour" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Type<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dbltype" class="form-control" runat="server">
                                    <asp:ListItem>PRE</asp:ListItem>
                                    <asp:ListItem>POST</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit & Save</button>
                        <a class="btn btn-danger" href="manage-policy.aspx">Back To List</a>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>
