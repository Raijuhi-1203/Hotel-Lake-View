<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="table-booking.aspx.cs" Inherits="admin_table_booking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">KOT Generate</h3>
                </div>

                <div class="card-body">

                    <div class="row">

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Table<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dbltable" AppendDataBoundItems="True" class="select2 form-control" data-live-search="true" runat="server">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Waiter<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblwaiter" AppendDataBoundItems="True" class="select2 form-control" data-live-search="true" runat="server">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Date<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtdate" TextMode="Date" runat="server" class="form-control" placeholder="" AutoPostBack="true" OnTextChanged="txtdate_TextChanged"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Bill No.<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtbillno" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">KOT No<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtkotno" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <b><asp:Label Text="Add Item" runat="server" class="mt-3" /></b>

                    <div class="row ml-0 mt-2">
                        <div id="gvAddrow" style="width:100%;">
                            <asp:GridView class="table table-bordered table-striped gvv" ID="Gridview1" runat="server" ShowFooter="true" AutoGenerateColumns="false" OnRowDataBound="Gridview1_RowDataBound" OnRowCreated="Gridview1_RowCreated">
                                <Columns>
                                    <asp:BoundField DataField="Item" HeaderText="Sr No." />
                                    <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="dblitem" class="select2 form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dblitem_SelectedIndexChanged"></asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Rate">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt2" class="form-control" runat="server" style="pointer-events:none;"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qty">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt3" class="form-control" runat="server" AutoPostBack="true" OnTextChanged="txt3_TextChanged"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Amount">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt4" class="form-control" runat="server" style="pointer-events:none;"></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add" OnClick="ButtonAdd_Click" CssClass="btn btn-danger" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkButton1" runat="server"
                                                OnClick="LinkButton1_Click"><i class="fa fa-trash-alt" style="color:red;"></i></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                    </div>
                    
                    <div class="row">

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Total Amount (₹)<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtotal" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Generate KOT</button>
                    </div>
                    
                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>

