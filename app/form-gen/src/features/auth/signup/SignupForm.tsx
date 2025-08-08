import { App, Form, Typography, Row, Col, Button, Input, Select } from 'antd';
import Recaptcha from "react-google-recaptcha"
import { useForm } from 'antd/es/form/Form';

const SignupForm = () => {
  const [form] = useForm();
  const { message } = App.useApp();

  // const { isPending, isError, data, error, mutateAsync
  // } = useMutation({
  //   mutationKey: ["login"],
  //   mutationFn: (loginDto: LoginDtoType) => {
  //     return authApi.Login(loginDto)
  //   }
  // })

  const OnFinish = async (values: any) => {
    console.log(values);
    // try {
    //   await mutateAsync(values)
    //   message.success("Success")
    // } catch (error) {
    //   const { data } = error.response
    //   console.log(data)
    //   message.error(data)
    //
    // }
  };
  const prefixSelector = (
    <Form.Item name="prefix" noStyle>
      <Select style={{ width: 70 }}>
        <Select.Option value="86">+86</Select.Option>
        <Select.Option value="87">+87</Select.Option>
        <Select.Option value="98">+98</Select.Option>
      </Select>
    </Form.Item >
  );

  function onChange(value) {
    console.log("Captcha value:", value);
  }

  return (
    <Form
      layout="vertical"
      style={{ minHeight: '400px' }}
      form={form}
      name="login-form"
      onFinish={OnFinish}
    >
      <Form.Item
        name="username"
        label="username"
        rules={[
          { required: true, message: 'username is Required' },
          { len: 6, message: 'length should be at least 6' },
        ]}
      >
        <Input size="large" placeholder="Please enter your email." />
      </Form.Item>

      <Form.Item
        name="email"
        label="Email"
        rules={[
          { required: true, message: 'Email is Required' },
          { type: 'email', message: 'Please enter a valid Email.' },
        ]}
      >
        <Input size="large" placeholder="Please enter your email." />
      </Form.Item>

      <Form.Item
        name="phonenumber"
        label="Phonenumber"
        rules={[{ required: true, message: 'phonenumber is Required' }, {
          pattern: /^\+?[0-9]{10,15}$/,
          message: 'Enter a valid phone number',
        },]}
      >
        <Input addonBefore={prefixSelector} size='large' />
      </Form.Item>

      <Row gutter={16}>
        <Col md={12} xs={24} >
          <Form.Item
            name="password"
            label="Password"
            rules={[{ required: true, message: 'password is Required' }]}
          >
            <Input.Password
              size="large"
              placeholder="Please enter your password."
            />
          </Form.Item>
        </Col>

        <Col md={12} xs={24} >
          <Form.Item
            name="password"
            label="Password"
            rules={[{ required: true, message: 'password is Required' }]}
          >
            <Input.Password
              size="large"
              placeholder="Please enter your password."
            />
          </Form.Item>
        </Col>


      </Row>
      <Form.Item style={{ display: "flex", justifyContent: "center" }}>
        <Recaptcha
          theme="dark"
          sitekey="6LdJgpgrAAAAAH4JW4dDDbBLp2hwfld6oyCIblbL"
          onChange={onChange}
        />
      </Form.Item>


      <Form.Item>
        <Row
          style={{ marginBlock: '24px' }}
          gutter={16}
          align={'middle'}
          justify={'center'}
        >
          <Col xs={{ span: 12 }} lg={{ span: 6 }}>
            <Button type="primary" htmlType="submit" style={{ width: '100%' }}>
              Submit
            </Button>
          </Col>

          <Col xs={{ span: 12 }} lg={{ span: 6 }}>
            <Button type="default" htmlType="reset" style={{ width: '100%' }}>
              Reset
            </Button>
          </Col>
        </Row>
      </Form.Item>
    </Form >
  );
};

export default SignupForm;
