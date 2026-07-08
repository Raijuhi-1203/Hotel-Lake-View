<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="add-staff.aspx.cs" Inherits="admin_add_staff" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Add Staff</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Name<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txt_name" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>


                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Mobile No.<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txt_mobileno" TextMode="Number" MaxLength="10" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Email<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txt_email" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>


                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Password<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txt_password" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>


                        <div class="col-md-12">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Address<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txt_address" TextMode="MultiLine" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>



                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit & Save</button>
                        <a class="btn btn-danger" href="manage-staff.aspx">Back To List</a>
                    </div>

                </div>



            </div>
        </div>
    </section>


    <br />



</asp:Content>
