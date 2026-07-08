<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="edit-gst-slab.aspx.cs" Inherits="admin_edit_gst_slab" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Add GST Slab</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">GST <span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblgst" AppendDataBoundItems="True" class="select2 form-control" data-live-search="true" runat="server">
                                </asp:DropDownList>
                            </div>
                        </div>
                        
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Start <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtstart" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">End <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtend" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit</button>
                        <a class="btn btn-danger" href="manage-gst-slab.aspx">Back To List</a>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>
