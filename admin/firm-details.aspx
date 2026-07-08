<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="firm-details.aspx.cs" Inherits="admin_firm_details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">
            <div class="card card-teal">

                <div class="card-header">
                    <h3 class="card-title">Firm Details</h3>
                </div>

                <div class="card-body">

                    <div class="row">

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Company <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtname" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Email <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtmail" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Mobile no <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtmobile" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">GSTIN No <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtgstin" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-12">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Address <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtaddress" TextMode="MultiLine" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit & Save</button>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

    <script>
        var input = document.getElementById('ContentPlaceHolder1_txt_speciality');
        var items = new Tagify(input);
    </script>

</asp:Content>
