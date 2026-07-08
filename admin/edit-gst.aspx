<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="edit-gst.aspx.cs" Inherits="admin_edit_gst" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Edit GST</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">GST<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtgst" runat="server" class="form-control" placeholder=""></asp:TextBox>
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
                                <label for="exampleInputPassword1">IGST (%)<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txigst" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit & Save</button>
                        <a class="btn btn-danger" href="manage-gst.aspx">Back To List</a>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>
