<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="refund-amount.aspx.cs" Inherits="admin_refund_amount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Refund Amount</h3>
                </div>
                <div class="card-body">
                    <div class="row">

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Visiter Id<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtxvisiterid" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Amount (₹)<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtamt" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit</button>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>

